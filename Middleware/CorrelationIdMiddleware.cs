using Microsoft.Extensions.Primitives;

namespace DotnetInventory.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;
    private const string CorrelationIdHeaderName = "X-Correlation-Id";

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Try to get ID from incoming request headers
        if (!context.Request.Headers.TryGetValue(CorrelationIdHeaderName, out StringValues correlationId))
        {
            // 2. If not present, generate a new one
            correlationId = Guid.NewGuid().ToString();
        }

        // 3. Store in HttpContext items so other parts of the app (like ExceptionMiddleware) can read it
        context.Items[CorrelationIdHeaderName] = correlationId.ToString();

        // 4. Add to Response headers so the client has the ID
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[CorrelationIdHeaderName] = correlationId;
            return Task.CompletedTask;
        });

        // 5. Begin a logging scope. All logs created within `_next` will automatically have this property.
        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId.ToString()
        }))
        {
            await _next(context);
        }
    }
}