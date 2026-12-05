using System.Net;
using System.Text.Json;
using PharmaPro.Core.DTOs.Common;

namespace PharmaPro.API.Middleware;

/// <summary>
/// Global exception handler — catches any unhandled exception and returns a
/// consistent ApiResponse envelope instead of the default HTML error page.
/// This prevents internal stack traces leaking to clients in production.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next   = next;
        _logger = logger;
        _env    = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = (int)HttpStatusCode.InternalServerError;

            var errors = _env.IsDevelopment()
                ? new[] { ex.Message, ex.StackTrace ?? string.Empty }
                : null;

            var response = ApiResponse.Fail("An unexpected error occurred.", errors);
            var json = JsonSerializer.Serialize(response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

            await context.Response.WriteAsync(json);
        }
    }
}
