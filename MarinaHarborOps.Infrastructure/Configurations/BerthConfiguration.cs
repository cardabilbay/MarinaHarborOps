using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Berth.
/// </summary>
public class BerthConfiguration : IEntityTypeConfiguration<Berth>
{
    public void Configure(EntityTypeBuilder<Berth> builder)
    {
        builder.ToTable("Berths");

        builder.HasKey(b => b.Id);

        // Indexes
        builder.HasIndex(b => b.BerthNumber).IsUnique();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.Type);
        builder.HasIndex(b => b.Section);

        // Properties with meaningful lengths
        builder.Property(b => b.BerthNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(b => b.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(BerthType.Medium);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .HasDefaultValue(BerthStatus.Available);

        builder.Property(b => b.MaxLengthInMeters)
            .HasPrecision(10, 2);

        builder.Property(b => b.MaxWidthInMeters)
            .HasPrecision(10, 2);

        builder.Property(b => b.MaxDraftInMeters)
            .HasPrecision(10, 2);

        builder.Property(b => b.BasePricePerDay)
            .HasPrecision(18, 2);

        builder.Property(b => b.PricePerMonth)
            .HasPrecision(18, 2);

        builder.Property(b => b.Section)
            .HasMaxLength(10);

        builder.Property(b => b.Notes)
            .HasMaxLength(500);

        // Relationships
        builder.HasMany(b => b.Bookings)
            .WithOne(bk => bk.Berth)
            .HasForeignKey(bk => bk.BerthId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
