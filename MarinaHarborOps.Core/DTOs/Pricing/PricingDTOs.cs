using System.ComponentModel.DataAnnotations;

namespace MarinaHarborOps.Core.DTOs.Pricing;

/// <summary>
/// DTO for creating/updating pricing configuration.
/// </summary>
public class CreatePricingConfigurationRequest
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Six month discount is required")]
    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
    public decimal SixMonthDiscountPercentage { get; set; } = 10m;

    [Required(ErrorMessage = "Twelve month discount is required")]
    [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
    public decimal TwelveMonthDiscountPercentage { get; set; } = 20m;

    [Required(ErrorMessage = "Base price per meter per day is required")]
    [Range(0, 1000, ErrorMessage = "Base price must be between 0 and 1000")]
    public decimal BasePricePerMeterPerDay { get; set; }

    [Required(ErrorMessage = "Water price is required")]
    [Range(0, 100, ErrorMessage = "Water price must be between 0 and 100")]
    public decimal WaterPricePerLiter { get; set; }

    [Required(ErrorMessage = "Waste disposal price is required")]
    [Range(0, 100, ErrorMessage = "Waste disposal price must be between 0 and 100")]
    public decimal WasteDisposalPricePerKg { get; set; }

    [Required(ErrorMessage = "Technical support hourly rate is required")]
    [Range(0, 1000, ErrorMessage = "Hourly rate must be between 0 and 1000")]
    public decimal TechnicalSupportHourlyRate { get; set; }

    [Required(ErrorMessage = "Fuel price is required")]
    [Range(0, 100, ErrorMessage = "Fuel price must be between 0 and 100")]
    public decimal FuelPricePerLiter { get; set; }

    [Required(ErrorMessage = "Electricity price is required")]
    [Range(0, 10, ErrorMessage = "Electricity price must be between 0 and 10")]
    public decimal ElectricityPricePerKwh { get; set; }

    [Required(ErrorMessage = "Cleaning base price is required")]
    [Range(0, 10000, ErrorMessage = "Cleaning price must be between 0 and 10000")]
    public decimal CleaningBasePrice { get; set; }

    [StringLength(10, ErrorMessage = "Currency code cannot exceed 10 characters")]
    public string Currency { get; set; } = "USD";

    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// DTO for pricing configuration response.
/// </summary>
public class PricingConfigurationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal SixMonthDiscountPercentage { get; set; }
    public decimal TwelveMonthDiscountPercentage { get; set; }
    public decimal BasePricePerMeterPerDay { get; set; }
    public decimal WaterPricePerLiter { get; set; }
    public decimal WasteDisposalPricePerKg { get; set; }
    public decimal TechnicalSupportHourlyRate { get; set; }
    public decimal FuelPricePerLiter { get; set; }
    public decimal ElectricityPricePerKwh { get; set; }
    public decimal CleaningBasePrice { get; set; }
    public string Currency { get; set; } = "USD";
    public bool IsActive { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for pricing configuration list item.
/// </summary>
public class PricingConfigurationListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal SixMonthDiscountPercentage { get; set; }
    public decimal TwelveMonthDiscountPercentage { get; set; }
    public string Currency { get; set; } = "USD";
    public bool IsActive { get; set; }
    public DateTime EffectiveFrom { get; set; }
}

/// <summary>
/// DTO for pricing configuration list response.
/// </summary>
public class PricingConfigurationListResponse
{
    public List<PricingConfigurationListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}
