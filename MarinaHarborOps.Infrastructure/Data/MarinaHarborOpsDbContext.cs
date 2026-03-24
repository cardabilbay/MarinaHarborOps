using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Configurations;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Entity Framework DbContext for the Marina Harbor Operations system.
/// Uses ASP.NET Core Identity with GUID primary keys.
/// </summary>
public class MarinaHarborOpsDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    /// <summary>
    /// Initializes a new instance of the MarinaHarborOpsDbContext.
    /// </summary>
    /// <param name="options">The DbContext options.</param>
    public MarinaHarborOpsDbContext(DbContextOptions<MarinaHarborOpsDbContext> options) : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<Boat> Boats => Set<Boat>();
    public DbSet<Berth> Berths => Set<Berth>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    public DbSet<TechnicalRequest> TechnicalRequests => Set<TechnicalRequest>();
    public DbSet<TechnicalTeam> TechnicalTeams => Set<TechnicalTeam>();
    public DbSet<PricingConfiguration> PricingConfigurations => Set<PricingConfiguration>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    /// <summary>
    /// Configures the entity mappings and relationships.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the Configurations folder
        modelBuilder.ApplyConfiguration(new AppUserConfiguration());
        modelBuilder.ApplyConfiguration(new AppRoleConfiguration());
        modelBuilder.ApplyConfiguration(new BoatConfiguration());
        modelBuilder.ApplyConfiguration(new BerthConfiguration());
        modelBuilder.ApplyConfiguration(new BookingConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceRequestConfiguration());
        modelBuilder.ApplyConfiguration(new TechnicalRequestConfiguration());
        modelBuilder.ApplyConfiguration(new TechnicalTeamConfiguration());
        modelBuilder.ApplyConfiguration(new PricingConfigurationConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());

        // Apply seed data
        modelBuilder.ApplyConfiguration(new AppRoleSeedConfiguration());
        modelBuilder.ApplyConfiguration(new AppUserSeedConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleSeedConfiguration());
        modelBuilder.ApplyConfiguration(new TechnicalTeamSeedConfiguration());
        modelBuilder.ApplyConfiguration(new BerthSeedConfiguration());
        modelBuilder.ApplyConfiguration(new BoatSeedConfiguration());
        modelBuilder.ApplyConfiguration(new PricingConfigurationSeedConfiguration());
    }
}
