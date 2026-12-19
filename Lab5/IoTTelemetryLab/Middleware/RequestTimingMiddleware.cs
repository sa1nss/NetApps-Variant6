using System.Diagnostics;
using IoTTelemetryLab.Data;
namespace IoTTelemetryLab.Middleware;
public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        SqlCommandCounter.Reset();
        var watch = Stopwatch.StartNew();
        try { await next(context); }
        finally
        {
            logger.LogInformation("{Method} {Path} -> {Status} in {Elapsed} ms; SQL: {Count}; TraceId: {TraceId}",
                context.Request.Method, context.Request.Path, context.Response.StatusCode,
                watch.ElapsedMilliseconds, SqlCommandCounter.Count, context.TraceIdentifier);
        }
    }
}
