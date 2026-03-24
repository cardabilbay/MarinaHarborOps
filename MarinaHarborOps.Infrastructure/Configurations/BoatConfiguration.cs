using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Boat.
/// </summary>
public class BoatConfiguration : IEntityTypeConfiguration<Boat>
{
    public void Configure(EntityTypeBuilder<Boat> builder)
    {
        builder.ToTable("Boats");

        builder.HasKey(b => b.Id);

        // Indexes
        builder.HasIndex(b => b.RegistrationNumber).IsUnique();
        builder.HasIndex(b => b.OwnerId);
        builder.HasIndex(b => b.Type);
        builder.HasIndex(b => b.CreatedAt);

        // Properties with meaningful lengths
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(b => b.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(b => b.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(BoatType.Other);

        builder.Property(b => b.LengthInMeters)
            .HasPrecision(10, 2);

        builder.Property(b => b.WidthInMeters)
            .HasPrecision(10, 2);

        builder.Property(b => b.DraftInMeters)
            .HasPrecision(10, 2);

        builder.Property(b => b.WeightInTonnes)
            .HasPrecision(10, 2);

        builder.Property(b => b.Manufacturer)
            .HasMaxLength(100);

        builder.Property(b => b.Model)
            .HasMaxLength(100);

        builder.Property(b => b.EngineType)
            .HasMaxLength(150);

        // Relationships
        builder.HasOne(b => b.Owner)
            .WithMany(u => u.Boats)
            .HasForeignKey(b => b.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.Bookings)
            .WithOne(bk => bk.Boat)
            .HasForeignKey(bk => bk.BoatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.ServiceRequests)
            .WithOne(sr => sr.Boat)
            .HasForeignKey(sr => sr.BoatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.TechnicalRequests)
            .WithOne(tr => tr.Boat)
            .HasForeignKey(tr => tr.BoatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
