using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for TechnicalTeam.
/// </summary>
public class TechnicalTeamConfiguration : IEntityTypeConfiguration<TechnicalTeam>
{
    public void Configure(EntityTypeBuilder<TechnicalTeam> builder)
    {
        builder.ToTable("TechnicalTeams");

        builder.HasKey(tt => tt.Id);

        // Indexes
        builder.HasIndex(tt => tt.Name);
        builder.HasIndex(tt => tt.Availability);
        builder.HasIndex(tt => tt.IsActive);

        // Properties with meaningful lengths
        builder.Property(tt => tt.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(tt => tt.Description)
            .HasMaxLength(500);

        builder.Property(tt => tt.Availability)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(TechnicalTeamAvailability.Available);

        builder.Property(tt => tt.TeamLeader)
            .HasMaxLength(100);

        builder.Property(tt => tt.ContactPhone)
            .HasMaxLength(20);

        builder.Property(tt => tt.ContactEmail)
            .HasMaxLength(150);

        builder.Property(tt => tt.Specializations)
            .HasMaxLength(500);

        // Relationships
        builder.HasMany(tt => tt.TechnicalRequests)
            .WithOne(tr => tr.AssignedTeam)
            .HasForeignKey(tr => tr.AssignedTeamId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
