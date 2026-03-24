using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for AppUser entity.
/// </summary>
public class AppUserSeedConfiguration : IEntityTypeConfiguration<AppUser>
{
    // Pre-defined GUIDs for users
    public static readonly Guid AdminUserId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid Operator1UserId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid Operator2UserId = Guid.Parse("10000000-0000-0000-0000-000000000003");
    public static readonly Guid Owner1UserId = Guid.Parse("10000000-0000-0000-0000-000000000004");
    public static readonly Guid Owner2UserId = Guid.Parse("10000000-0000-0000-0000-000000000005");
    public static readonly Guid Owner3UserId = Guid.Parse("10000000-0000-0000-0000-000000000006");
    public static readonly Guid Owner4UserId = Guid.Parse("10000000-0000-0000-0000-000000000007");
    public static readonly Guid Owner5UserId = Guid.Parse("10000000-0000-0000-0000-000000000008");
    public static readonly Guid Tech1UserId = Guid.Parse("10000000-0000-0000-0000-000000000009");
    public static readonly Guid Tech2UserId = Guid.Parse("10000000-0000-0000-0000-000000000010");

    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        // Test password for all seeded users: Marina123!
        // Generated using ASP.NET Core Identity PasswordHasher
        const string passwordHash = "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==";

        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            // Admin user
            new AppUser
            {
                Id = AdminUserId,
                UserName = "admin@marinaharbor.com",
                NormalizedUserName = "ADMIN@MARINAHARBOR.COM",
                Email = "admin@marinaharbor.com",
                NormalizedEmail = "ADMIN@MARINAHARBOR.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "System",
                LastName = "Administrator",
                PhoneNumber = "+1-555-0100",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = createdAt
            },

            // Operators
            new AppUser
            {
                Id = Operator1UserId,
                UserName = "operator1@marinaharbor.com",
                NormalizedUserName = "OPERATOR1@MARINAHARBOR.COM",
                Email = "operator1@marinaharbor.com",
                NormalizedEmail = "OPERATOR1@MARINAHARBOR.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "John",
                LastName = "Smith",
                PhoneNumber = "+1-555-0101",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = createdAt
            },
            new AppUser
            {
                Id = Operator2UserId,
                UserName = "operator2@marinaharbor.com",
                NormalizedUserName = "OPERATOR2@MARINAHARBOR.COM",
                Email = "operator2@marinaharbor.com",
                NormalizedEmail = "OPERATOR2@MARINAHARBOR.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "Sarah",
                LastName = "Johnson",
                PhoneNumber = "+1-555-0102",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = createdAt
            },

            // Boat/Yacht Owners
            new AppUser
            {
                Id = Owner1UserId,
                UserName = "owner1@example.com",
                NormalizedUserName = "OWNER1@EXAMPLE.COM",
                Email = "owner1@example.com",
                NormalizedEmail = "OWNER1@EXAMPLE.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "Michael",
                LastName = "Williams",
                PhoneNumber = "+1-555-0201",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id = Owner2UserId,
                UserName = "owner2@example.com",
                NormalizedUserName = "OWNER2@EXAMPLE.COM",
                Email = "owner2@example.com",
                NormalizedEmail = "OWNER2@EXAMPLE.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "Emily",
                LastName = "Brown",
                PhoneNumber = "+1-555-0202",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id = Owner3UserId,
                UserName = "owner3@example.com",
                NormalizedUserName = "OWNER3@EXAMPLE.COM",
                Email = "owner3@example.com",
                NormalizedEmail = "OWNER3@EXAMPLE.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "David",
                LastName = "Miller",
                PhoneNumber = "+1-555-0203",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 2, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id = Owner4UserId,
                UserName = "owner4@example.com",
                NormalizedUserName = "OWNER4@EXAMPLE.COM",
                Email = "owner4@example.com",
                NormalizedEmail = "OWNER4@EXAMPLE.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "Jennifer",
                LastName = "Davis",
                PhoneNumber = "+1-555-0204",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppUser
            {
                Id = Owner5UserId,
                UserName = "owner5@example.com",
                NormalizedUserName = "OWNER5@EXAMPLE.COM",
                Email = "owner5@example.com",
                NormalizedEmail = "OWNER5@EXAMPLE.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "Robert",
                LastName = "Wilson",
                PhoneNumber = "+1-555-0205",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 3, 15, 0, 0, 0, DateTimeKind.Utc)
            },

            // Technical Team Members
            new AppUser
            {
                Id = Tech1UserId,
                UserName = "tech1@marinaharbor.com",
                NormalizedUserName = "TECH1@MARINAHARBOR.COM",
                Email = "tech1@marinaharbor.com",
                NormalizedEmail = "TECH1@MARINAHARBOR.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "James",
                LastName = "Taylor",
                PhoneNumber = "+1-555-0301",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = createdAt
            },
            new AppUser
            {
                Id = Tech2UserId,
                UserName = "tech2@marinaharbor.com",
                NormalizedUserName = "TECH2@MARINAHARBOR.COM",
                Email = "tech2@marinaharbor.com",
                NormalizedEmail = "TECH2@MARINAHARBOR.COM",
                EmailConfirmed = true,
                PasswordHash = passwordHash,
                FirstName = "Lisa",
                LastName = "Anderson",
                PhoneNumber = "+1-555-0302",
                PhoneNumberConfirmed = true,
                IsActive = true,
                CreatedAt = createdAt
            }
        );
    }
}
