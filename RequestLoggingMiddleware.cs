using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Generate a short 8-character unique correlation ID
        string correlationId = Guid.NewGuid().ToString("N")[..8];

        // 2. Inject it into the Response Headers BEFORE down-stream processing (so it isn't too late!)
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // 3. Log the entry line
        _logger.LogInformation("--> HTTP {Method} {Path} [Correlation ID: {CorrelationId}]", 
            context.Request.Method, context.Request.Path, correlationId);

        // 4. Time the execution of the rest of the pipeline
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            // 5. Log the exit line with response details and elapsed time
            _logger.LogInformation("<-- HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms [Correlation ID: {CorrelationId}]", 
                context.Request.Method, context.Request.Path, context.Response.StatusCode, stopwatch.ElapsedMilliseconds, correlationId);
        }
    }
}