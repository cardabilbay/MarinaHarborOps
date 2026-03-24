using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for PricingConfiguration.
/// </summary>
public class PricingConfigurationConfiguration : IEntityTypeConfiguration<PricingConfiguration>
{
    public void Configure(EntityTypeBuilder<PricingConfiguration> builder)
    {
        builder.ToTable("PricingConfigurations");

        builder.HasKey(pc => pc.Id);

        // Indexes
        builder.HasIndex(pc => pc.Name);
        builder.HasIndex(pc => pc.IsActive);
        builder.HasIndex(pc => pc.EffectiveFrom);
        builder.HasIndex(pc => new { pc.IsActive, pc.EffectiveFrom });

        // Properties with meaningful lengths
        builder.Property(pc => pc.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(pc => pc.Description)
            .HasMaxLength(500);

        builder.Property(pc => pc.SixMonthDiscountPercentage)
            .HasPrecision(5, 2)
            .HasDefaultValue(10m);

        builder.Property(pc => pc.TwelveMonthDiscountPercentage)
            .HasPrecision(5, 2)
            .HasDefaultValue(20m);

        builder.Property(pc => pc.BasePricePerMeterPerDay)
            .HasPrecision(18, 2);

        builder.Property(pc => pc.WaterPricePerLiter)
            .HasPrecision(18, 4);

        builder.Property(pc => pc.WasteDisposalPricePerKg)
            .HasPrecision(18, 2);

        builder.Property(pc => pc.TechnicalSupportHourlyRate)
            .HasPrecision(18, 2);

        builder.Property(pc => pc.FuelPricePerLiter)
            .HasPrecision(18, 3);

        builder.Property(pc => pc.ElectricityPricePerKwh)
            .HasPrecision(18, 4);

        builder.Property(pc => pc.CleaningBasePrice)
            .HasPrecision(18, 2);

        builder.Property(pc => pc.Currency)
            .HasMaxLength(3)
            .HasDefaultValue("USD");
    }
}
