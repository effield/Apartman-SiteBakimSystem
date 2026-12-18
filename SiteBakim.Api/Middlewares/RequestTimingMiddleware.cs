using System.Diagnostics;

namespace SiteBakim.Api.Middlewares;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;

        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;
            context.Response.Headers.Append("X-Response-Time-Ms", $"{elapsedMs}ms");
            _logger.LogInformation("HTTP {Method} {Path} tamamlandı. Süre: {Elapsed}ms", method, path, elapsedMs);
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
