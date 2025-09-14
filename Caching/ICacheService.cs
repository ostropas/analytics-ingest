namespace AnalyticsServer.Caching;

public interface ICacheService<in TKey>
{
    T GetOrCreate<T>(TKey key) where T : class, new();
}

public class CacheService<TKey> : ICacheService<TKey> where TKey : notnull
{
    private Dictionary<TKey, object> _cache = new();

    public T GetOrCreate<T>(TKey key) where T : class, new()
    {
        if (_cache.TryGetValue(key, out var value))
        {
            return (T)value;
        }

        var newValue = new T();
        _cache[key] = newValue!;
        return newValue;
    }
}
