using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for AppRole.
/// </summary>
public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        builder.ToTable("Roles");

        // Primary key is inherited from IdentityRole<Guid>

        // Properties
        builder.Property(r => r.Description)
            .HasMaxLength(300);

        builder.Property(r => r.IsSystemRole)
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(r => r.Name).IsUnique();
    }
}
