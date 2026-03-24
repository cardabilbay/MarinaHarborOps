using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for AppRole entity.
/// </summary>
public class AppRoleSeedConfiguration : IEntityTypeConfiguration<AppRole>
{
    // Pre-defined GUIDs for roles
    public static readonly Guid AdminRoleId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    public static readonly Guid OperatorRoleId = Guid.Parse("00000000-0000-0000-0000-000000000002");
    public static readonly Guid OwnerRoleId = Guid.Parse("00000000-0000-0000-0000-000000000003");
    public static readonly Guid TechnicalTeamRoleId = Guid.Parse("00000000-0000-0000-0000-000000000004");

    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new AppRole
            {
                Id = AdminRoleId,
                Name = RoleNames.Admin,
                NormalizedName = RoleNames.Admin.ToUpperInvariant(),
                Description = "System administrator with full access",
                IsSystemRole = true,
                CreatedAt = createdAt
            },
            new AppRole
            {
                Id = OperatorRoleId,
                Name = RoleNames.Operator,
                NormalizedName = RoleNames.Operator.ToUpperInvariant(),
                Description = "Marina operator who approves bookings and technical requests",
                IsSystemRole = true,
                CreatedAt = createdAt
            },
            new AppRole
            {
                Id = OwnerRoleId,
                Name = RoleNames.Owner,
                NormalizedName = RoleNames.Owner.ToUpperInvariant(),
                Description = "Boat or yacht owner who can request services and bookings",
                IsSystemRole = true,
                CreatedAt = createdAt
            },
            new AppRole
            {
                Id = TechnicalTeamRoleId,
                Name = RoleNames.TechnicalTeam,
                NormalizedName = RoleNames.TechnicalTeam.ToUpperInvariant(),
                Description = "Technical team member who handles technical support requests",
                IsSystemRole = true,
                CreatedAt = createdAt
            }
        );
    }
}
