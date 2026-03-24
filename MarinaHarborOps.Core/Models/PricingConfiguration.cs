namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents pricing configuration rules for the marina.
/// </summary>
public class PricingConfiguration : BaseEntity
{
    /// <summary>
    /// Name of the pricing rule.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the pricing rule.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Discount percentage for 6-month bookings.
    /// </summary>
    public decimal SixMonthDiscountPercentage { get; set; } = 10m;

    /// <summary>
    /// Discount percentage for 12-month (annual) bookings.
    /// </summary>
    public decimal TwelveMonthDiscountPercentage { get; set; } = 20m;

    /// <summary>
    /// Base price per meter of boat length per day.
    /// </summary>
    public decimal BasePricePerMeterPerDay { get; set; }

    /// <summary>
    /// Price per liter of water.
    /// </summary>
    public decimal WaterPricePerLiter { get; set; }

    /// <summary>
    /// Price per kg of waste disposal.
    /// </summary>
    public decimal WasteDisposalPricePerKg { get; set; }

    /// <summary>
    /// Hourly rate for technical support.
    /// </summary>
    public decimal TechnicalSupportHourlyRate { get; set; }

    /// <summary>
    /// Price per liter of fuel.
    /// </summary>
    public decimal FuelPricePerLiter { get; set; }

    /// <summary>
    /// Price per kWh of electricity.
    /// </summary>
    public decimal ElectricityPricePerKwh { get; set; }

    /// <summary>
    /// Cleaning service base price.
    /// </summary>
    public decimal CleaningBasePrice { get; set; }

    /// <summary>
    /// Currency code (e.g., USD, EUR).
    /// </summary>
    public string Currency { get; set; } = "USD";

    /// <summary>
    /// Whether this configuration is currently active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Effective date for this pricing.
    /// </summary>
    public DateTime EffectiveFrom { get; set; }

    /// <summary>
    /// End date for this pricing (if applicable).
    /// </summary>
    public DateTime? EffectiveTo { get; set; }
}
