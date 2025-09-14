using AnalyticsServer.Caching;
using AnalyticsServer.Repository;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public class AnalyticsEventBufferService(ICacheService<string> _cacheService, IDataPool _dataPool, Func<AnalyticsDbContext> dbContextFactory, IConfiguration configuration) : BackgroundService
{
    private int _bufferAwaitSeconds = int.Parse(configuration["BufferAwaitSeconds"] ?? "1");
    private int _bufferMaxSize = int.Parse(configuration["BufferMaxSize"] ?? "1");
    private readonly object _bufferLock = new();
    
    private const int _insertCount = 7;
    
    private List<IDisposable> _disposables = new(_insertCount);
    private List<Task> _tasks = new(_insertCount);
    
    private (Task, IDisposable?) Insert<T>(string cacheName, Func<T[], int, AnalyticsDbContext, Task> func) where T : struct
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
            var copy = _dataPool.GetBuffer<T>(buffer.Count);
            combinedDisposable.Add(new ActionDisposable<T[]>(ref copy, _dataPool.ReturnBuffer));
            lock (_bufferLock)
            {
                buffer.CopyTo(ref copy, true);
            }

            var eventsContext = dbContextFactory.Invoke();
            combinedDisposable.Add(eventsContext);
            task = func(copy, count, eventsContext);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        return (task, combinedDisposable);
    }

    private void AddToCache((Task, IDisposable?) val)
    {
        var (task, disposable) = val;
        if (!task.IsCompleted)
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
        Console.WriteLine("Flush await seconds: " + _bufferAwaitSeconds);
        while (!stoppingToken.IsCancellationRequested)
        {
            var eventRes = Insert<AnalyticsEvent>(MemoryCacheKeys.KAnalyticCacheKey,
                (e, count, context) => context.InsertEventsAsync(e, count));
            AddToCache(eventRes);
            
            var boolRes = Insert<AnalyticsBoolParameter>(MemoryCacheKeys.KBoolParameterKey,
                (e, count, context) => context.InsertBooleanParametersAsync(e, count));
            AddToCache(boolRes);
            
            var dateTimeRes = Insert<AnalyticsDateTimeParameter>(MemoryCacheKeys.KDateTimeParameterKey,
                (e, count, context) => context.InsertDateTimeParametersAsync(e, count));
            AddToCache(dateTimeRes);
            
            var doubleRes = Insert<AnalyticsDoubleParameter>(MemoryCacheKeys.KDoubleParameterKey,
                (e, count, context) => context.InsertDoubleTimeParametersAsync(e, count));
            AddToCache(doubleRes);
            
            var guidRes = Insert<AnalyticsGuidParameter>(MemoryCacheKeys.KGuidParameterKey,
                (e, count, context) => context.InsertGuidParametersAsync(e, count));
            AddToCache(guidRes);
            
            var intRes = Insert<AnalyticsIntParameter>(MemoryCacheKeys.KIntParameterKey,
                (e, count, context) => context.InsertIntParametersAsync(e, count));
            AddToCache(intRes);
            
            var stringRes = Insert<AnalyticsStringParameter>(MemoryCacheKeys.KStringParameterKey,
                (e, count, context) => context.InsertStringParametersAsync(e, count));
            AddToCache(stringRes);

            if (_tasks.Count > 0)
            {
                Console.WriteLine("Flushing analytics event buffer to database...");
                await Task.WhenAll(_tasks);
                Console.WriteLine("Flush complete.");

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