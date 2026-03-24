using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MarinaHarborOps.API.Extensions;

/// <summary>
/// Extension methods for ASP.NET Core Identity configuration.
/// </summary>
public static class IdentityExtensions
{
    /// <summary>
    /// Configures ASP.NET Core Identity with GUID keys.
    /// </summary>
    public static IServiceCollection AddIdentityConfiguration(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder> dbContextOptions)
    {
        services.AddDbContext<MarinaHarborOpsDbContext>(dbContextOptions);

        services.AddIdentity<AppUser, AppRole>(options =>
        {
            // Password settings
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<MarinaHarborOpsDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}
