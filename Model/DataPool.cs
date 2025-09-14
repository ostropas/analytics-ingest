using System.Buffers;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public interface IDataPool
{
    T[] GetBuffer<T>(int minLength);
    void ReturnBuffer<T>(T[] buffer);
}

public class DataPool : IDataPool
{
    private Dictionary<Type, object> _pools = new();

    public DataPool()
    {
        _pools[typeof(AnalyticsEvent)] = ArrayPool<AnalyticsEvent>.Create();
        _pools[typeof(AnalyticsBoolParameter)] = ArrayPool<AnalyticsBoolParameter>.Create();
        _pools[typeof(AnalyticsDateTimeParameter)] = ArrayPool<AnalyticsDateTimeParameter>.Create();
        _pools[typeof(AnalyticsIntParameter)] = ArrayPool<AnalyticsIntParameter>.Create();
        _pools[typeof(AnalyticsDoubleParameter)] = ArrayPool<AnalyticsDoubleParameter>.Create();
        _pools[typeof(AnalyticsStringParameter)] = ArrayPool<AnalyticsStringParameter>.Create();
        _pools[typeof(AnalyticsGuidParameter)] = ArrayPool<AnalyticsGuidParameter>.Create();
    }

    public T[] GetBuffer<T>(int minLength)
    {
        var t = typeof(T);
        if (!_pools.TryGetValue(t, out var res))
        {
            res = ArrayPool<AnalyticsEvent>.Create();
            _pools[t] = res;
        }
        var pool = (ArrayPool<T>)res;
        return pool.Rent(minLength);
    }

    public void ReturnBuffer<T>(T[] buffer)
    {
        var t = typeof(T);
        var pool = (ArrayPool<T>)_pools[t];
        pool.Return(buffer, true);
    }
}