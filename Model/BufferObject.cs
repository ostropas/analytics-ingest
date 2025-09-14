using System.Collections.Concurrent;

namespace AnalyticsServer.Model;

public class BufferObject<T>
{
    ConcurrentQueue<T> _queue = new();
    ReaderWriterLockSlim _lock = new();
    
    public int Count => _queue.Count;

    public void Add(T item)
    {
        _lock.EnterReadLock();
        try
        {
            _queue.Enqueue(item);
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public void AddRange(T[] items, int count)
    {
        _lock.EnterReadLock();
        try
        {
            for (int i = 0; i < count; i++)
            {
                _queue.Enqueue(items[i]);
            }
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }
    
    public void CopyTo(ref T[] array, bool clearOriginal)
    {
        _lock.EnterWriteLock();
        try
        {
            if (array.Length < _queue.Count)
            {
                Array.Resize(ref array, _queue.Count * 2);
            }

            _queue.CopyTo(array, 0);
            if (clearOriginal) _queue.Clear();
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }
}