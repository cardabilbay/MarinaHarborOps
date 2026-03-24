using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for PricingConfiguration entity.
/// </summary>
public class PricingConfigurationSeedConfiguration : IEntityTypeConfiguration<PricingConfiguration>
{
    // Pre-defined GUID for pricing configuration
    public static readonly Guid DefaultPricingId = Guid.Parse("50000000-0000-0000-0000-000000000001");

    public void Configure(EntityTypeBuilder<PricingConfiguration> builder)
    {
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new PricingConfiguration
            {
                Id = DefaultPricingId,
                Name = "Standard Pricing 2024",
                Description = "Default pricing configuration for the marina",
                SixMonthDiscountPercentage = 10m,      // 10% discount for 6 months
                TwelveMonthDiscountPercentage = 20m,    // 20% discount for 12 months
                BasePricePerMeterPerDay = 5.00m,        // $5 per meter per day
                WaterPricePerLiter = 0.005m,            // $0.005 per liter
                WasteDisposalPricePerKg = 0.50m,        // $0.50 per kg
                TechnicalSupportHourlyRate = 85.00m,    // $85 per hour
                FuelPricePerLiter = 1.25m,              // $1.25 per liter
                ElectricityPricePerKwh = 0.15m,         // $0.15 per kWh
                CleaningBasePrice = 150.00m,            // $150 base cleaning price
                Currency = "USD",
                IsActive = true,
                EffectiveFrom = createdAt,
                CreatedAt = createdAt
            }
        );
    }
}
