using System.Diagnostics;

namespace UserManagementAPI.Infrastructure;

/// <summary>Auditing: logs HTTP method, path, and final status code (and duration) for requests that reach this stage of the pipeline.</summary>
public sealed class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path.HasValue ? context.Request.Path.Value! : "/";
        var sw = Stopwatch.StartNew();

        try
        {
            await next(context);
        }
        finally
        {
            sw.Stop();
            logger.LogInformation(
                "HTTP {Method} {Path} -> {StatusCode} ({ElapsedMs} ms)",
                method,
                path,
                context.Response.StatusCode,
                sw.ElapsedMilliseconds);
        }
    }
}
