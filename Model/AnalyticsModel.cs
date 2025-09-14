using AnalyticsServer.Caching;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public class AnalyticsModel(ICacheService<string> _memoryCache)
{
    public void AddEvents(AnalyticsEvent[] analyticsEvents, int count) => AddRange(MemoryCacheKeys.KAnalyticCacheKey, analyticsEvents, count);
    public void AddEvent(AnalyticsEvent analyticsEvents) => Add(MemoryCacheKeys.KAnalyticCacheKey, analyticsEvents);
    public void AddBoolParameters(AnalyticsBoolParameter[] parameters, int count) => AddRange(MemoryCacheKeys.KBoolParameterKey, parameters, count);
    public void AddDateTimeParameters(AnalyticsDateTimeParameter[] parameters, int count) => AddRange(MemoryCacheKeys.KDateTimeParameterKey, parameters, count);
    public void AddDoubleParameters(AnalyticsDoubleParameter[] parameters, int count) => AddRange(MemoryCacheKeys.KDoubleParameterKey, parameters, count);
    public void AddGuidParameters(AnalyticsGuidParameter[] parameters, int count) => AddRange(MemoryCacheKeys.KGuidParameterKey, parameters, count);
    public void AddIntParameters(AnalyticsIntParameter[] parameters, int count) => AddRange(MemoryCacheKeys.KIntParameterKey, parameters, count);
    public void AddStringParameters(AnalyticsStringParameter[] parameters, int count) => AddRange(MemoryCacheKeys.KStringParameterKey, parameters, count);
    

    private void Add<T>(string cacheKey, T obj) where T : struct
    {
        var buffer = _memoryCache.GetOrCreate<BufferObject<T>>(cacheKey);
        buffer.Add(obj);
    }
    
    private void AddRange<T>(string cacheKey, T[] objs, int count) where T : struct
    {
        if (objs.Length == 0) return;
        var buffer = _memoryCache.GetOrCreate<BufferObject<T>>(cacheKey);
        buffer.AddRange(objs, count);
    }
}