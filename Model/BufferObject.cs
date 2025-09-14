using System.Collections.Concurrent;

namespace AnalyticsServer.Model;

public class BufferObject<T>
{
    ConcurrentQueue<T> _queue = new();
    
    public int Count => _queue.Count;

    public void Add(T item)
    {
        _queue.Enqueue(item);
    }

    public void AddRange(T[] items, int count)
    {
        for (int i = 0; i < count; i++)
        {
            _queue.Enqueue(items[i]);
        }
    }
    
    public void CopyTo(ref T[] array)
    {
        if (array.Length < _queue.Count)
        {
            Array.Resize(ref array, _queue.Count * 2);
        }

        _queue.CopyTo(array, 0);
    }
    
    public void Clear()
    {
        _queue.Clear();
    }
}