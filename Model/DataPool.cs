using System.Buffers;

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
        _pools[typeof(bool)] = ArrayPool<bool>.Create();
        _pools[typeof(DateTime)] = ArrayPool<DateTime>.Create();
        _pools[typeof(int)] = ArrayPool<int>.Create();
        _pools[typeof(double)] = ArrayPool<double>.Create();
        _pools[typeof(string)] = ArrayPool<string>.Create();
        _pools[typeof(Guid)] = ArrayPool<Guid>.Create();
    }

    public T[] GetBuffer<T>(int minLength)
    {
        var t = typeof(T);
        var pool = (ArrayPool<T>)_pools[t];
        return pool.Rent(minLength);
    }

    public void ReturnBuffer<T>(T[] buffer)
    {
        var t = typeof(T);
        var pool = (ArrayPool<T>)_pools[t];
        pool.Return(buffer);
    }
}