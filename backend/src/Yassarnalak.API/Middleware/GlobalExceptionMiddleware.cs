using System.Text.Json;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.API.Middleware;

public class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException vex => (vex.StatusCode, vex.Message, vex.Errors),
            AppException aex => (aex.StatusCode, aex.Message, (IDictionary<string, string[]>?)null),
            UnauthorizedAccessException uex => (401, uex.Message, (IDictionary<string, string[]>?)null),
            KeyNotFoundException kex => (404, kex.Message, (IDictionary<string, string[]>?)null),
            _ => (500, "An unexpected error occurred.", (IDictionary<string, string[]>?)null)
        };

        if (statusCode == 500)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(message, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}
