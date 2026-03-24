using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for ServiceRequest.
/// </summary>
public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.ToTable("ServiceRequests");

        builder.HasKey(sr => sr.Id);

        // Indexes
        builder.HasIndex(sr => sr.UserId);
        builder.HasIndex(sr => sr.BoatId);
        builder.HasIndex(sr => sr.BookingId);
        builder.HasIndex(sr => sr.ServiceType);
        builder.HasIndex(sr => sr.Status);
        builder.HasIndex(sr => sr.PaymentStatus);
        builder.HasIndex(sr => sr.CreatedAt);

        // Properties with meaningful lengths
        builder.Property(sr => sr.ServiceType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(sr => sr.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(ServiceRequestStatus.Pending);

        builder.Property(sr => sr.PaymentStatus)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(PaymentStatus.Pending);

        builder.Property(sr => sr.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(sr => sr.Price)
            .HasPrecision(18, 2);

        builder.Property(sr => sr.Quantity)
            .HasPrecision(10, 2);

        builder.Property(sr => sr.Unit)
            .HasMaxLength(20);

        builder.Property(sr => sr.Notes)
            .HasMaxLength(1000);

        builder.Property(sr => sr.OperatorNotes)
            .HasMaxLength(1000);

        // Relationships
        builder.HasOne(sr => sr.User)
            .WithMany(u => u.ServiceRequests)
            .HasForeignKey(sr => sr.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sr => sr.Boat)
            .WithMany(b => b.ServiceRequests)
            .HasForeignKey(sr => sr.BoatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sr => sr.Booking)
            .WithMany()
            .HasForeignKey(sr => sr.BookingId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
