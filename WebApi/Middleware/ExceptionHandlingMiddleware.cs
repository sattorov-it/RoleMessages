using Application.Common;

namespace WebApi.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            // Подробности только в лог, клиенту без stack trace
            logger.LogError(ex, "Unhandled error");
            var status = ex is BadHttpRequestException bad ? bad.StatusCode : 500;
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(status, status == 500 ? "Internal server error" : "Bad request"));
        }
    }
}
