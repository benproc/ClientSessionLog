namespace ClientSessionLog.Web.Services.Diagnostics;

public sealed class RequestLoggingService(ILogger<RequestLoggingService> logger)
{
    private readonly ILogger<RequestLoggingService> _logger = logger;

    public IDisposable BeginRequestScope(HttpContext context)
    {
        var correlationId = context.TraceIdentifier;
        return _logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["Path"] = context.Request.Path.ToString()
        })!;
    }

    public void LogStarted(HttpContext context)
    {
        _logger.LogInformation("Handling {Method} {Path}", context.Request.Method, context.Request.Path);
    }

    public void LogCompleted(HttpContext context)
    {
        _logger.LogInformation("Completed {Method} {Path} with status code {StatusCode}", context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
}
