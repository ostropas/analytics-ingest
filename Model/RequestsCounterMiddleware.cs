namespace AnalyticsServer.Model;

public class RequestsCounterMiddleware : IDisposable, IAsyncDisposable
{
    private readonly ILogger<RequestsCounterMiddleware> _logger;
    private readonly RequestDelegate _next;

    private int _requestsCount;
    private ITimer _timer;

    public RequestsCounterMiddleware(ILogger<RequestsCounterMiddleware> logger, RequestDelegate next)
    {
        _logger = logger;
        _next = next;

        _timer = new Timer(_ =>
        {
            var count = Interlocked.Exchange(ref _requestsCount, 0);
            _logger.LogInformation($"Requests per minute: {count}");
        }, null, 0, 1000 * 60);
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        Interlocked.Increment(ref _requestsCount);
        await _next(context);
    }

    public void Dispose()
    {
        _timer.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _timer.DisposeAsync();
    }
}