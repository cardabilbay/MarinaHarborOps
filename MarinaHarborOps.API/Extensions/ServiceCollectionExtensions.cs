using MarinaHarborOps.Infrastructure.Repositories;
using MarinaHarborOps.Infrastructure.Services;

namespace MarinaHarborOps.API.Extensions;

/// <summary>
/// Extension methods for service collection configuration.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all repositories with scoped lifetime.
    /// </summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<AuthRepository>();
        services.AddScoped<BoatRepository>();
        services.AddScoped<BerthRepository>();
        services.AddScoped<BookingRepository>();
        services.AddScoped<ServiceRequestRepository>();
        services.AddScoped<TechnicalRequestRepository>();
        services.AddScoped<TechnicalTeamRepository>();
        services.AddScoped<PricingConfigurationRepository>();

        return services;
    }

    /// <summary>
    /// Registers all application services with scoped lifetime.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<BoatService>();
        services.AddScoped<BerthService>();
        services.AddScoped<BookingService>();
        services.AddScoped<ServiceRequestService>();
        services.AddScoped<TechnicalRequestService>();
        services.AddScoped<TechnicalTeamService>();
        services.AddScoped<PricingConfigurationService>();

        return services;
    }
}
