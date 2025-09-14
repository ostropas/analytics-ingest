namespace AnalyticsServer.Model;

public class ActionDisposable<T> : IDisposable
{
    private Action<T> _action;
    private T _obj;

    public ActionDisposable(ref T obj, Action<T> action)
    {
        _obj = obj;
        _action = action;
    }

    public void Dispose()
    {
        _action(_obj);
    }
}

public class CombinedDisposable : IDisposable
{
    private List<IDisposable> _disposables = new();
    
    public void Add(IDisposable disposable)
    {
        _disposables.Add(disposable);
    }

    public void Dispose()
    {
        foreach (var disposable in _disposables)
        {
            disposable.Dispose();
        }
    }
}