using AnalyticsServer.Caching;
using AnalyticsServer.Model.Pool;
using AnalyticsServer.Repository;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public class AnalyticsEventBufferService : BackgroundService
{
    private int _bufferAwaitSeconds;
    private int _bufferMaxSize;
    private readonly object _bufferLock = new();
    
    private const int _insertCount = 7;
    
    private List<IDisposable> _disposables = new(_insertCount);
    private List<Task> _tasks = new(_insertCount);
    private readonly ICacheService<string> _cacheService;
    private readonly IDataPool _dataPool;
    private readonly Func<IAnalyticsDbContext> _dbContextFactory;
    private readonly IObjectPool _objectPool;
    private readonly ILogger<AnalyticsEventBufferService> _logger;

    public AnalyticsEventBufferService(ICacheService<string> cacheService,
        IDataPool dataPool,
        Func<IAnalyticsDbContext> dbContextFactory,
        IConfiguration configuration,
        IObjectPool objectPool, ILogger<AnalyticsEventBufferService> logger)
    {
        _cacheService = cacheService;
        _dataPool = dataPool;
        _dbContextFactory = dbContextFactory;
        _objectPool = objectPool;
        _logger = logger;
        _bufferAwaitSeconds = int.Parse(configuration["BufferAwaitSeconds"] ?? "1");
        _bufferMaxSize = int.Parse(configuration["BufferMaxSize"] ?? "1");
    }

    private (Task, IDisposable?) Insert<T>(string cacheName, Func<T[], int, IAnalyticsDbContext, Task> func, Action<T> disposeObj) where T : struct
    {
        var buffer = _cacheService.GetOrCreate<BufferObject<T>>(cacheName);
        if (buffer.Count == 0)
            return (Task.CompletedTask, null);
        
        Task task = Task.CompletedTask;
        var combinedDisposable = new CombinedDisposable();
        try
        {
            int count = buffer.Count;
            if (count == 0) return (task, null);
            var copy = _dataPool.GetBuffer<T>(count);
            combinedDisposable.Add(new ActionDisposable<T[]>(ref copy, copyState =>
            {
                for (int i = 0; i < count; i++)
                {
                    disposeObj(copyState[i]);
                }
                _dataPool.ReturnBuffer(copyState);
            }));
            lock (_bufferLock)
            {
                buffer.CopyTo(ref copy, true);
            }

            var eventsContext = _dbContextFactory.Invoke();
            combinedDisposable.Add(eventsContext);
            task = func(copy, count, eventsContext);
        }
        catch (Exception e)
        {
            _logger.LogCritical(e.ToString());
        }

        return (task, combinedDisposable);
    }

    private void AddToCache((Task, IDisposable?) val)
    {
        var (task, disposable) = val;
        if (!task.IsCompleted || task.Exception != null)
        {
            _tasks.Add(task);
        }

        if (disposable != null)
        {
            _disposables.Add(disposable);
        }
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation($"Flush await seconds: {_bufferAwaitSeconds}");
        while (!stoppingToken.IsCancellationRequested)
        {
            var eventRes = Insert<AnalyticsEvent>(MemoryCacheKeys.KAnalyticCacheKey,
                (e, count, context) => context.InsertEventsAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values)
                );
            AddToCache(eventRes);
            
            var boolRes = Insert<AnalyticsBoolParameter>(MemoryCacheKeys.KBoolParameterKey,
                (e, count, context) => context.InsertBooleanParametersAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values));
            AddToCache(boolRes);
            
            var dateTimeRes = Insert<AnalyticsDateTimeParameter>(MemoryCacheKeys.KDateTimeParameterKey,
                (e, count, context) => context.InsertDateTimeParametersAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values));
            AddToCache(dateTimeRes);
            
            var doubleRes = Insert<AnalyticsDoubleParameter>(MemoryCacheKeys.KDoubleParameterKey,
                (e, count, context) => context.InsertDoubleTimeParametersAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values));
            AddToCache(doubleRes);
            
            var guidRes = Insert<AnalyticsGuidParameter>(MemoryCacheKeys.KGuidParameterKey,
                (e, count, context) => context.InsertGuidParametersAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values));
            AddToCache(guidRes);
            
            var intRes = Insert<AnalyticsIntParameter>(MemoryCacheKeys.KIntParameterKey,
                (e, count, context) => context.InsertIntParametersAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values));
            AddToCache(intRes);
            
            var stringRes = Insert<AnalyticsStringParameter>(MemoryCacheKeys.KStringParameterKey,
                (e, count, context) => context.InsertStringParametersAsync(e, count, stoppingToken),
                obj => _objectPool.Return(obj.Values));
            AddToCache(stringRes);

            if (_tasks.Count > 0)
            {
                try
                {
                    await Task.WhenAll(_tasks);
                }
                catch (Exception e)
                {
                    _logger.LogCritical(e.ToString());
                }

                foreach (var disposable in _disposables)
                {
                    disposable.Dispose();
                }

                _disposables.Clear();
                _tasks.Clear();
            }

            var buffer = _cacheService.GetOrCreate<BufferObject<AnalyticsEvent>>(MemoryCacheKeys.KAnalyticCacheKey);
            int time = 0;
            int step = 100;
            

            while (time < _bufferAwaitSeconds * 1000 && buffer.Count < _bufferMaxSize)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(step), stoppingToken);
                time += step;
            }
        }
    }
}