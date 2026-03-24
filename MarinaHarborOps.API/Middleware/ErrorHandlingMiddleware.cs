using System.Net;
using System.Text.Json;
using MarinaHarborOps.Core.DTOs.Auth;

namespace MarinaHarborOps.API.Middleware;

/// <summary>
/// Centralized error handling middleware for consistent API error responses.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        // Handle specific HTTP status codes that weren't handled by controllers
        if (!context.Response.HasStarted)
        {
            switch (context.Response.StatusCode)
            {
                case (int)HttpStatusCode.Unauthorized:
                    await WriteErrorResponseAsync(context, HttpStatusCode.Unauthorized, 
                        "Unauthorized", "You are not authenticated. Please log in.");
                    break;

                case (int)HttpStatusCode.Forbidden:
                    await WriteErrorResponseAsync(context, HttpStatusCode.Forbidden,
                        "Forbidden", "You do not have permission to access this resource.");
                    break;
            }
        }
    }

    private async Task WriteErrorResponseAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string code,
        string message)
    {
        context.Response.ContentType = "application/json";

        var response = new AuthErrorResponse
        {
            Code = code,
            Message = message
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

/// <summary>
/// Extension method to register the error handling middleware.
/// </summary>
public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ErrorHandlingMiddleware>();
    }
}
