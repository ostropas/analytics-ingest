using AnalyticsServer.Repository;
using Microsoft.Extensions.Caching.Memory;

namespace AnalyticsServer.Model;

public class AnalyticsEventBufferService(IMemoryCache memoryCache, Func<AnalyticsDbContext> dbContextFactory, IConfiguration configuration) : BackgroundService
{
    private int _bufferAwaitSeconds = int.Parse(configuration["BufferAwaitSeconds"] ?? "1");
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (memoryCache.TryGetValue(MemoryCacheKeys.KAnalyticCacheKey, out List<AnalyticsEvent> buffer) && buffer.Count > 0)
            {
                try
                {
                    Console.WriteLine("Flushing analytics event buffer to database...");
                    
                    var context = dbContextFactory.Invoke();
                    await context.InsertEventsAsync(buffer);
                    var groupedByType = buffer
                        .SelectMany(be => be.Parameters)
                        .GroupBy(p => p.GetType());
                    foreach (var group in groupedByType)
                    {
                        await context.InsertParametersAsync(group.Key, group);
                    }
                    
                    buffer.Clear();
                    memoryCache.Set(MemoryCacheKeys.KAnalyticCacheKey, buffer);
                    Console.WriteLine("Flush complete.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            await Task.Delay(TimeSpan.FromSeconds(_bufferAwaitSeconds), stoppingToken);
        }
    }
}