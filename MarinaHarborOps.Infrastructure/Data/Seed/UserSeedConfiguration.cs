using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for User entity.
/// </summary>
public class UserSeedConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Note: In production, passwords should be properly hashed using a secure algorithm like BCrypt or Argon2
        // The hash below is a placeholder representing "Password123!" hashed with a simple demo hash
        var passwordHash = "hashed_password_placeholder_change_in_production";

        builder.HasData(
            // Admin user
            new User
            {
                Id = 1,
                Email = "admin@marinaharbor.com",
                PasswordHash = passwordHash,
                FirstName = "System",
                LastName = "Administrator",
                PhoneNumber = "+1-555-0100",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            // Operators
            new User
            {
                Id = 2,
                Email = "operator1@marinaharbor.com",
                PasswordHash = passwordHash,
                FirstName = "John",
                LastName = "Smith",
                PhoneNumber = "+1-555-0101",
                Role = UserRole.Operator,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 3,
                Email = "operator2@marinaharbor.com",
                PasswordHash = passwordHash,
                FirstName = "Sarah",
                LastName = "Johnson",
                PhoneNumber = "+1-555-0102",
                Role = UserRole.Operator,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            // Boat/Yacht Owners
            new User
            {
                Id = 4,
                Email = "owner1@example.com",
                PasswordHash = passwordHash,
                FirstName = "Michael",
                LastName = "Williams",
                PhoneNumber = "+1-555-0201",
                Role = UserRole.Owner,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 5,
                Email = "owner2@example.com",
                PasswordHash = passwordHash,
                FirstName = "Emily",
                LastName = "Brown",
                PhoneNumber = "+1-555-0202",
                Role = UserRole.Owner,
                IsActive = true,
                CreatedAt = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 6,
                Email = "owner3@example.com",
                PasswordHash = passwordHash,
                FirstName = "David",
                LastName = "Miller",
                PhoneNumber = "+1-555-0203",
                Role = UserRole.Owner,
                IsActive = true,
                CreatedAt = new DateTime(2024, 2, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 7,
                Email = "owner4@example.com",
                PasswordHash = passwordHash,
                FirstName = "Jennifer",
                LastName = "Davis",
                PhoneNumber = "+1-555-0204",
                Role = UserRole.Owner,
                IsActive = true,
                CreatedAt = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 8,
                Email = "owner5@example.com",
                PasswordHash = passwordHash,
                FirstName = "Robert",
                LastName = "Wilson",
                PhoneNumber = "+1-555-0205",
                Role = UserRole.Owner,
                IsActive = true,
                CreatedAt = new DateTime(2024, 3, 15, 0, 0, 0, DateTimeKind.Utc)
            },

            // Technical Team Members
            new User
            {
                Id = 9,
                Email = "tech1@marinaharbor.com",
                PasswordHash = passwordHash,
                FirstName = "James",
                LastName = "Taylor",
                PhoneNumber = "+1-555-0301",
                Role = UserRole.TechnicalTeam,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 10,
                Email = "tech2@marinaharbor.com",
                PasswordHash = passwordHash,
                FirstName = "Lisa",
                LastName = "Anderson",
                PhoneNumber = "+1-555-0302",
                Role = UserRole.TechnicalTeam,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
