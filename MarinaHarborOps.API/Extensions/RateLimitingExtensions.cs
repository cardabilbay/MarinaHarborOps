using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Extensions;

/// <summary>
/// Extension methods for rate limiting configuration.
/// </summary>
public static class RateLimitingExtensions
{
    /// <summary>
    /// Policy names for rate limiting.
    /// </summary>
    public static class RateLimitPolicies
    {
        /// <summary>
        /// Strict rate limiting for authentication endpoints.
        /// 5 requests per 30 seconds per IP address.
        /// No queuing - immediate rejection on limit exceeded.
        /// </summary>
        public const string AuthStrict = "auth-strict";

        /// <summary>
        /// General rate limiting for standard API endpoints.
        /// 100 requests per minute with token bucket algorithm.
        /// Allows bursts up to 100 tokens, replenishing at 100/minute.
        /// </summary>
        public const string General = "general";

        /// <summary>
        /// Relaxed rate limiting for read-only endpoints.
        /// 200 requests per minute with token bucket algorithm.
        /// </summary>
        public const string Relaxed = "relaxed";
    }

    /// <summary>
    /// Configures rate limiting with tiered policies.
    /// </summary>
    public static IServiceCollection AddRateLimitingConfiguration(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Auth endpoints: 5 requests per 30 seconds - strict protection against brute force
            options.AddFixedWindowLimiter(RateLimitPolicies.AuthStrict, limiterOptions =>
            {
                limiterOptions.PermitLimit = 5;
                limiterOptions.Window = TimeSpan.FromSeconds(30);
                limiterOptions.QueueLimit = 0; // No queuing for security endpoints
                limiterOptions.AutoReplenishment = true;
            });

            // General endpoints: 100 requests per minute with token bucket
            // Token bucket allows legitimate bursts while maintaining overall rate
            options.AddTokenBucketLimiter(RateLimitPolicies.General, limiterOptions =>
            {
                limiterOptions.TokenLimit = 100;
                limiterOptions.TokensPerPeriod = 100;
                limiterOptions.ReplenishmentPeriod = TimeSpan.FromMinutes(1);
                limiterOptions.QueueLimit = 10;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.AutoReplenishment = true;
            });

            // Relaxed for read-only: 200 requests per minute
            options.AddTokenBucketLimiter(RateLimitPolicies.Relaxed, limiterOptions =>
            {
                limiterOptions.TokenLimit = 200;
                limiterOptions.TokensPerPeriod = 200;
                limiterOptions.ReplenishmentPeriod = TimeSpan.FromMinutes(1);
                limiterOptions.QueueLimit = 20;
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.AutoReplenishment = true;
            });

            // Global limiter as fallback (partitioned by IP address)
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var partitionKey = GetClientIdentifier(context);
                
                return RateLimitPartition.GetTokenBucketLimiter(
                    partitionKey: partitionKey,
                    factory: _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 150,
                        TokensPerPeriod = 150,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        QueueLimit = 15,
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        AutoReplenishment = true
                    });
            });

            // Rejection response
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<HttpContext>>();
                var clientIp = GetClientIdentifier(context.HttpContext);
                
                logger.LogWarning("Rate limit exceeded for client: {ClientIp}, Path: {Path}", 
                    clientIp, context.HttpContext.Request.Path);

                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";
                
                // Add Retry-After header (60 seconds)
                context.HttpContext.Response.Headers.RetryAfter = "60";

                var response = new
                {
                    Code = "RateLimited",
                    Message = "Too many requests. Please try again later.",
                    RetryAfterSeconds = 60
                };

                await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken);
            };
        });

        return services;
    }

    /// <summary>
    /// Gets a client identifier for rate limiting.
    /// Uses authenticated user ID if available, otherwise falls back to IP address.
    /// </summary>
    private static string GetClientIdentifier(HttpContext context)
    {
        // Prefer authenticated user ID for authenticated requests
        var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            return $"user:{userId}";
        }

        // Fall back to IP address
        var ip = context.Connection.RemoteIpAddress?.ToString();
        
        // Handle proxied requests
        if (context.Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedFor))
        {
            var forwardedIp = forwardedFor.FirstOrDefault()?.Split(',').FirstOrDefault()?.Trim();
            if (!string.IsNullOrEmpty(forwardedIp))
            {
                ip = forwardedIp;
            }
        }
        else if (context.Request.Headers.TryGetValue("X-Real-IP", out var realIp))
        {
            ip = realIp.FirstOrDefault();
        }

        return $"ip:{ip ?? "unknown"}";
    }
}
