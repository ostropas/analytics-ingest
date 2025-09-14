using System.Collections.Concurrent;

namespace AnalyticsServer.Model.Pool;

public interface IObjectPool
{
    object[] Rent(int count);
    void Return(object[] obj);
}

public class ObjectPool : IObjectPool
{
    Dictionary<int, ConcurrentQueue<object[]>> _pools = new();
    
    public object[] Rent(int count)
    {
        var queue = GetQueue(count);

        if (!queue.TryDequeue(out var res))
        {
            res = new object[count];
        }

        return res;
    }

    public void Return(object[] obj)
    {
        if (obj == null) return;
        var queue = GetQueue(obj.Length);
        queue.Enqueue(obj);
    }
    
    private ConcurrentQueue<object[]> GetQueue(int count)
    {
        if (!_pools.TryGetValue(count, out var queue))
        {
            queue = new ConcurrentQueue<object[]>();
            _pools[count] = queue;
        }

        return queue;
    }
}