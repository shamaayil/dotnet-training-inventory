using System.Net;
using System.Text.Json;

namespace DotnetInventory.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Retrieve the Correlation ID from items (set by CorrelationIdMiddleware)
        var correlationId = context.Items["X-Correlation-Id"]?.ToString();

        var response = new ErrorResponse(
            Success: false,
            Message: "An internal server error occurred.",
            Details: exception.Message, // In production, hide this
            CorrelationId: correlationId 
        );

        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        switch (exception)
        {
            case KeyNotFoundException:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                response = response with { Message = "Resource not found." };
                break;
            case ArgumentException:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                response = response with { Message = "Invalid argument provided." };
                break;
        }

        var json = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(json);
    }
}

// Added CorrelationId to the record
public record ErrorResponse(bool Success, string Message, string Details, string? CorrelationId = null);