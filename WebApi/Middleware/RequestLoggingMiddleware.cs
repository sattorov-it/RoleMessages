using System.Diagnostics;
using System.Security.Claims;

namespace WebApi.Middleware;

// Пишем только метод, путь, статус, время и Id. Тело и query string (там токен SignalR) не пишем.
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();
        await next(context);
        logger.LogInformation("{Method} {Path} => {StatusCode} in {Elapsed} ms, user: {UserId}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            timer.ElapsedMilliseconds,
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous");
    }
}
