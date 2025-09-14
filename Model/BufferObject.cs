namespace AnalyticsServer.Model;

public class BufferObject<T>
{
    private T[] _items = new T[0];
    private int _count;
    
    public int Count => _count;

    public void Add(T item)
    {
        if (_count == _items.Length)
        {
            Array.Resize(ref _items, _count + 1);
        }
        _items[_count - 1] = item;
        _count++;
    }

    public void AddRange(T[] items)
    {
        int targetLength = _count + items.Length;
        if (targetLength > _items.Length)
        {
            int newSize = Math.Max(targetLength, _items.Length * 2);
            Array.Resize(ref _items, newSize);
        }
        Array.Copy(items, 0, _items, _count, items.Length);
        _count = targetLength;
    }
    
    public void CopyTo(ref T[] array)
    {
        if (array.Length < _items.Length)
        {
            Array.Resize(ref array, _items.Length);
        }
        Array.Copy(_items, array, _count);
    }
    
    public void Clear()
    {
        Array.Clear(_items, 0, _count);
        _count = 0;
    }
}