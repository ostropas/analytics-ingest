using AnalyticsServer.Repository.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace AnalyticsServer.Model;

public class AnalyticsModel(IMemoryCache memoryCache)
{
    private IMemoryCache _memoryCache = memoryCache;
    public void AddEvents(AnalyticsEvent[] analyticsEvents) => AddRange(MemoryCacheKeys.KAnalyticCacheKey, analyticsEvents);
    public void AddEvent(AnalyticsEvent analyticsEvents) => Add(MemoryCacheKeys.KAnalyticCacheKey, analyticsEvents);
    public void AddBoolParameters(AnalyticsBoolParameter[] parameters) => AddRange(MemoryCacheKeys.KBoolParameterKey, parameters);
    public void AddDateTimeParameters(AnalyticsDateTimeParameter[] parameters) => AddRange(MemoryCacheKeys.KDateTimeParameterKey, parameters);
    public void AddDoubleParameters(AnalyticsDoubleParameter[] parameters) => AddRange(MemoryCacheKeys.KDoubleParameterKey, parameters);
    public void AddGuidParameters(AnalyticsGuidParameter[] parameters) => AddRange(MemoryCacheKeys.KGuidParameterKey, parameters);
    public void AddIntParameters(AnalyticsIntParameter[] parameters) => AddRange(MemoryCacheKeys.KIntParameterKey, parameters);
    public void AddStringParameters(AnalyticsStringParameter[] parameters) => AddRange(MemoryCacheKeys.KStringParameterKey, parameters);
    

    private void Add<T>(string cacheKey, T obj) where T : struct
    {
        var buffer = _memoryCache.GetOrCreate(cacheKey, entry => new BufferObject<T>());
        buffer.Add(obj);
        _memoryCache.Set(cacheKey, buffer);
    }
    
    private void AddRange<T>(string cacheKey, T[] objs) where T : struct
    {
        if (objs.Length == 0) return;
        var buffer = _memoryCache.GetOrCreate(cacheKey, entry => new BufferObject<T>());
        buffer.AddRange(objs);
        _memoryCache.Set(cacheKey, buffer);
    }
}