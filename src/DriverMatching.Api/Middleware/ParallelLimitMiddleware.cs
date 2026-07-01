namespace DriverMatching.Api.Middleware;

/// <summary>
/// Собственная реализация ограничения одновременно обрабатываемых запросов.
/// При превышении лимита возвращает 503 Service Unavailable.
/// </summary>
public sealed class ParallelLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly int _limit;
    private int _current;

    public ParallelLimitMiddleware(RequestDelegate next, int limit)
    {
        _next = next;
        _limit = limit;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var current = Interlocked.Increment(ref _current);
        try
        {
            if (current > _limit)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Сервис временно недоступен: превышен лимит одновременных запросов.");
                return;
            }

            await _next(context);
        }
        finally
        {
            Interlocked.Decrement(ref _current);
        }
    }
}
