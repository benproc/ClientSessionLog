namespace ClientSessionLog.Web.Services.Diagnostics;

public sealed class RequestLoggingMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context, RequestLoggingService loggingService)
    {
        using var scope = loggingService.BeginRequestScope(context);
        loggingService.LogStarted(context);
        await _next(context);
        loggingService.LogCompleted(context);
    }
}
