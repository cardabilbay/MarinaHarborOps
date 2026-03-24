using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for TechnicalTeam entity.
/// </summary>
public class TechnicalTeamSeedConfiguration : IEntityTypeConfiguration<TechnicalTeam>
{
    // Pre-defined GUIDs for technical teams
    public static readonly Guid Team1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
    public static readonly Guid Team2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");
    public static readonly Guid Team3Id = Guid.Parse("30000000-0000-0000-0000-000000000003");
    public static readonly Guid Team4Id = Guid.Parse("30000000-0000-0000-0000-000000000004");
    public static readonly Guid Team5Id = Guid.Parse("30000000-0000-0000-0000-000000000005");

    public void Configure(EntityTypeBuilder<TechnicalTeam> builder)
    {
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new TechnicalTeam
            {
                Id = Team1Id,
                Name = "Engine Specialists",
                Description = "Expert team for engine maintenance and repair",
                Availability = TechnicalTeamAvailability.Available,
                TeamLeader = "James Taylor",
                ContactPhone = "+1-555-0301",
                ContactEmail = "engine.team@marinaharbor.com",
                TeamSize = 4,
                Specializations = "Engine Repair,Engine Maintenance,Fuel Systems,Propulsion Systems",
                IsActive = true,
                CreatedAt = createdAt
            },
            new TechnicalTeam
            {
                Id = Team2Id,
                Name = "Electrical Systems Team",
                Description = "Specialized in marine electrical systems and electronics",
                Availability = TechnicalTeamAvailability.Available,
                TeamLeader = "Lisa Anderson",
                ContactPhone = "+1-555-0302",
                ContactEmail = "electrical.team@marinaharbor.com",
                TeamSize = 3,
                Specializations = "Electrical Systems,Navigation Equipment,Communication Systems,Battery Systems",
                IsActive = true,
                CreatedAt = createdAt
            },
            new TechnicalTeam
            {
                Id = Team3Id,
                Name = "Hull & Structural Team",
                Description = "Expert team for hull repairs and structural maintenance",
                Availability = TechnicalTeamAvailability.Available,
                TeamLeader = "Mark Thompson",
                ContactPhone = "+1-555-0303",
                ContactEmail = "hull.team@marinaharbor.com",
                TeamSize = 5,
                Specializations = "Hull Repair,Fiberglass Work,Painting,Structural Repairs",
                IsActive = true,
                CreatedAt = createdAt
            },
            new TechnicalTeam
            {
                Id = Team4Id,
                Name = "Plumbing & Water Systems",
                Description = "Specialized in marine plumbing and water systems",
                Availability = TechnicalTeamAvailability.Busy,
                TeamLeader = "Nancy White",
                ContactPhone = "+1-555-0304",
                ContactEmail = "plumbing.team@marinaharbor.com",
                TeamSize = 2,
                Specializations = "Plumbing,Water Systems,Waste Systems,Bilge Pumps",
                IsActive = true,
                CreatedAt = createdAt
            },
            new TechnicalTeam
            {
                Id = Team5Id,
                Name = "Rigging & Sails Team",
                Description = "Expert team for sailboat rigging and sail maintenance",
                Availability = TechnicalTeamAvailability.Available,
                TeamLeader = "Peter Martin",
                ContactPhone = "+1-555-0305",
                ContactEmail = "rigging.team@marinaharbor.com",
                TeamSize = 3,
                Specializations = "Rigging,Sail Repair,Mast Work,Winches",
                IsActive = true,
                CreatedAt = createdAt
            }
        );
    }
}
