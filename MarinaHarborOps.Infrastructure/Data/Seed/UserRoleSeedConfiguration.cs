using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for IdentityUserRole entity (user-role assignments).
/// </summary>
public class UserRoleSeedConfiguration : IEntityTypeConfiguration<IdentityUserRole<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
    {
        builder.HasData(
            // Admin user -> Admin role
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.AdminUserId,
                RoleId = AppRoleSeedConfiguration.AdminRoleId
            },

            // Operator users -> Operator role
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Operator1UserId,
                RoleId = AppRoleSeedConfiguration.OperatorRoleId
            },
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Operator2UserId,
                RoleId = AppRoleSeedConfiguration.OperatorRoleId
            },

            // Owner users -> Owner role
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Owner1UserId,
                RoleId = AppRoleSeedConfiguration.OwnerRoleId
            },
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Owner2UserId,
                RoleId = AppRoleSeedConfiguration.OwnerRoleId
            },
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Owner3UserId,
                RoleId = AppRoleSeedConfiguration.OwnerRoleId
            },
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Owner4UserId,
                RoleId = AppRoleSeedConfiguration.OwnerRoleId
            },
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Owner5UserId,
                RoleId = AppRoleSeedConfiguration.OwnerRoleId
            },

            // Technical team users -> TechnicalTeam role
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Tech1UserId,
                RoleId = AppRoleSeedConfiguration.TechnicalTeamRoleId
            },
            new IdentityUserRole<Guid>
            {
                UserId = AppUserSeedConfiguration.Tech2UserId,
                RoleId = AppRoleSeedConfiguration.TechnicalTeamRoleId
            }
        );
    }
}
