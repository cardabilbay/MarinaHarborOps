using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Booking.
/// </summary>
public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        // Indexes
        builder.HasIndex(b => b.UserId);
        builder.HasIndex(b => b.BoatId);
        builder.HasIndex(b => b.BerthId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.StartDate);
        builder.HasIndex(b => b.EndDate);
        builder.HasIndex(b => new { b.BerthId, b.StartDate, b.EndDate });
        builder.HasIndex(b => b.PaymentStatus);

        // Properties with meaningful lengths
        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(BookingStatus.Pending);

        builder.Property(b => b.PaymentStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(PaymentStatus.Pending);

        builder.Property(b => b.BasePrice)
            .HasPrecision(18, 2);

        builder.Property(b => b.DiscountPercentage)
            .HasPrecision(5, 2);

        builder.Property(b => b.DiscountAmount)
            .HasPrecision(18, 2);

        builder.Property(b => b.FinalPrice)
            .HasPrecision(18, 2);

        builder.Property(b => b.RejectionReason)
            .HasMaxLength(500);

        builder.Property(b => b.Notes)
            .HasMaxLength(1000);

        builder.Property(b => b.ContactPhone)
            .HasMaxLength(20);

        // Relationships
        builder.HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Boat)
            .WithMany(bt => bt.Bookings)
            .HasForeignKey(b => b.BoatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Berth)
            .WithMany(br => br.Bookings)
            .HasForeignKey(b => b.BerthId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.ApprovedByOperator)
            .WithMany()
            .HasForeignKey(b => b.ApprovedByOperatorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
