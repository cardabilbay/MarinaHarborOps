using MarinaHarborOps.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MarinaHarborOps.API.Extensions;

/// <summary>
/// Extension methods for health checks configuration.
/// </summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Configures health checks with database connectivity verification.
    /// </summary>
    public static IServiceCollection AddHealthChecksConfiguration(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", tags: new[] { "database", "critical" })
            .AddCheck<ApplicationHealthCheck>("application", tags: new[] { "application" });

        return services;
    }

    /// <summary>
    /// Maps health check endpoints with detailed responses.
    /// </summary>
    public static WebApplication MapHealthChecksEndpoints(this WebApplication app)
    {
        // Main health endpoint - returns detailed JSON
        app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            ResponseWriter = WriteDetailedHealthResponse
        });

        // Liveness probe - simple 200/503 for orchestration
        app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            Predicate = _ => false // No checks, just returns 200 if app is running
        });

        // Readiness probe - checks if app can receive traffic
        app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("critical"),
            ResponseWriter = WriteDetailedHealthResponse
        });

        return app;
    }

    /// <summary>
    /// Writes a detailed JSON health response.
    /// </summary>
    private static async Task WriteDetailedHealthResponse(
        HttpContext context,
        Microsoft.Extensions.Diagnostics.HealthChecks.HealthReport report)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration.TotalMilliseconds,
            timestamp = DateTime.UtcNow.ToString("O"),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                duration = entry.Value.Duration.TotalMilliseconds,
                data = entry.Value.Data.Any() ? entry.Value.Data : null,
                tags = entry.Value.Tags
            }),
            info = new
            {
                machineName = Environment.MachineName,
                environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                application = "Marina Harbor Operations API",
                version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0"
            }
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}

/// <summary>
/// Custom health check for database connectivity with detailed status.
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly MarinaHarborOpsDbContext _dbContext;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(MarinaHarborOpsDbContext dbContext, ILogger<DatabaseHealthCheck> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Test database connectivity with a simple query
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            
            if (!canConnect)
            {
                _logger.LogError("Database health check failed: Cannot connect to database");
                return HealthCheckResult.Unhealthy(
                    "Cannot connect to database. Connection failed.",
                    data: new Dictionary<string, object>
                    {
                        ["connectionTimeMs"] = stopwatch.ElapsedMilliseconds
                    });
            }

            // Get additional database information
            var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken);
            var appliedMigrations = await _dbContext.Database.GetAppliedMigrationsAsync(cancellationToken);
            
            // Execute a lightweight query to verify database is responsive
            var userCount = await _dbContext.Users.CountAsync(cancellationToken);

            stopwatch.Stop();

            var data = new Dictionary<string, object>
            {
                ["connectionTimeMs"] = stopwatch.ElapsedMilliseconds,
                ["appliedMigrations"] = appliedMigrations.Count(),
                ["pendingMigrations"] = pendingMigrations.Count(),
                ["userCount"] = userCount,
                ["databaseProvider"] = _dbContext.Database.ProviderName ?? "Unknown"
            };

            if (pendingMigrations.Any())
            {
                _logger.LogWarning("Database health check: Pending migrations detected");
                return HealthCheckResult.Degraded(
                    $"Database is operational but has {pendingMigrations.Count()} pending migration(s).",
                    data: data);
            }

            _logger.LogDebug("Database health check passed in {Duration}ms", stopwatch.ElapsedMilliseconds);
            return HealthCheckResult.Healthy(
                "Database is operational and all migrations are applied.",
                data: data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed with exception");
            return HealthCheckResult.Unhealthy(
                "Database health check failed with an exception.",
                exception: ex,
                data: new Dictionary<string, object>
                {
                    ["errorType"] = ex.GetType().Name,
                    ["errorMessage"] = ex.Message
                });
        }
    }
}

/// <summary>
/// Application-level health check for general system status.
/// </summary>
public class ApplicationHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public ApplicationHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var data = new Dictionary<string, object>
            {
                ["uptime"] = DateTime.UtcNow - System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime(),
                ["workingSetMB"] = GC.GetTotalMemory(false) / 1024 / 1024,
                ["environment"] = _configuration["ASPNETCORE_ENVIRONMENT"] ?? "Unknown"
            };

            return Task.FromResult(HealthCheckResult.Healthy(
                "Application is running normally.",
                data: data));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(
                "Application health check failed.",
                exception: ex));
        }
    }
}
