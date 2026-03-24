using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for TechnicalRequest.
/// </summary>
public class TechnicalRequestConfiguration : IEntityTypeConfiguration<TechnicalRequest>
{
    public void Configure(EntityTypeBuilder<TechnicalRequest> builder)
    {
        builder.ToTable("TechnicalRequests");

        builder.HasKey(tr => tr.Id);

        // Indexes
        builder.HasIndex(tr => tr.UserId);
        builder.HasIndex(tr => tr.BoatId);
        builder.HasIndex(tr => tr.BookingId);
        builder.HasIndex(tr => tr.Status);
        builder.HasIndex(tr => tr.Priority);
        builder.HasIndex(tr => tr.AssignedTeamId);
        builder.HasIndex(tr => tr.PaymentStatus);
        builder.HasIndex(tr => tr.CreatedAt);

        // Properties with meaningful lengths
        builder.Property(tr => tr.ServiceType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(ServiceType.TechnicalSupport);

        builder.Property(tr => tr.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(TechnicalRequestStatus.PendingOperatorReview);

        builder.Property(tr => tr.PaymentStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(PaymentStatus.Pending);

        builder.Property(tr => tr.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(tr => tr.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(tr => tr.Priority)
            .HasDefaultValue(3);

        builder.Property(tr => tr.OperatorRejectionReason)
            .HasMaxLength(500);

        builder.Property(tr => tr.EstimatedHours)
            .HasPrecision(10, 2);

        builder.Property(tr => tr.ActualHours)
            .HasPrecision(10, 2);

        builder.Property(tr => tr.EstimatedCost)
            .HasPrecision(18, 2);

        builder.Property(tr => tr.FinalCost)
            .HasPrecision(18, 2);

        builder.Property(tr => tr.TeamNotes)
            .HasMaxLength(2000);

        builder.Property(tr => tr.Notes)
            .HasMaxLength(1000);

        builder.Property(tr => tr.PartsUsed)
            .HasMaxLength(2000);

        // Relationships
        builder.HasOne(tr => tr.User)
            .WithMany(u => u.TechnicalRequests)
            .HasForeignKey(tr => tr.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(tr => tr.Boat)
            .WithMany(b => b.TechnicalRequests)
            .HasForeignKey(tr => tr.BoatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(tr => tr.Booking)
            .WithMany()
            .HasForeignKey(tr => tr.BookingId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(tr => tr.ReviewedByOperator)
            .WithMany()
            .HasForeignKey(tr => tr.ReviewedByOperatorId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(tr => tr.AssignedTeam)
            .WithMany(tt => tt.TechnicalRequests)
            .HasForeignKey(tr => tr.AssignedTeamId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(tr => tr.AssignedByOperator)
            .WithMany()
            .HasForeignKey(tr => tr.AssignedByOperatorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
