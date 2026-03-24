using System.ComponentModel.DataAnnotations;
using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.DTOs.Berths;

/// <summary>
/// DTO for creating a new berth.
/// </summary>
public class CreateBerthRequest
{
    [Required(ErrorMessage = "Berth number is required")]
    [StringLength(20, ErrorMessage = "Berth number cannot exceed 20 characters")]
    public string BerthNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Berth type is required")]
    public BerthType Type { get; set; }

    [Required(ErrorMessage = "Maximum length is required")]
    [Range(1, 500, ErrorMessage = "Maximum length must be between 1 and 500 meters")]
    public decimal MaxLengthInMeters { get; set; }

    [Required(ErrorMessage = "Maximum width is required")]
    [Range(1, 100, ErrorMessage = "Maximum width must be between 1 and 100 meters")]
    public decimal MaxWidthInMeters { get; set; }

    [Required(ErrorMessage = "Maximum draft is required")]
    [Range(0.5, 50, ErrorMessage = "Maximum draft must be between 0.5 and 50 meters")]
    public decimal MaxDraftInMeters { get; set; }

    [Required(ErrorMessage = "Base price per day is required")]
    [Range(0, 10000, ErrorMessage = "Base price must be between 0 and 10,000")]
    public decimal BasePricePerDay { get; set; }

    [Required(ErrorMessage = "Price per month is required")]
    [Range(0, 500000, ErrorMessage = "Monthly price must be between 0 and 500,000")]
    public decimal PricePerMonth { get; set; }

    public bool HasElectricity { get; set; }
    public bool HasWater { get; set; }
    public bool HasFuel { get; set; }

    [StringLength(50, ErrorMessage = "Section cannot exceed 50 characters")]
    public string? Section { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating an existing berth.
/// </summary>
public class UpdateBerthRequest
{
    [Required(ErrorMessage = "Berth type is required")]
    public BerthType Type { get; set; }

    [Required(ErrorMessage = "Berth status is required")]
    public BerthStatus Status { get; set; }

    [Range(1, 500, ErrorMessage = "Maximum length must be between 1 and 500 meters")]
    public decimal MaxLengthInMeters { get; set; }

    [Range(1, 100, ErrorMessage = "Maximum width must be between 1 and 100 meters")]
    public decimal MaxWidthInMeters { get; set; }

    [Range(0.5, 50, ErrorMessage = "Maximum draft must be between 0.5 and 50 meters")]
    public decimal MaxDraftInMeters { get; set; }

    [Range(0, 10000, ErrorMessage = "Base price must be between 0 and 10,000")]
    public decimal BasePricePerDay { get; set; }

    [Range(0, 500000, ErrorMessage = "Monthly price must be between 0 and 500,000")]
    public decimal PricePerMonth { get; set; }

    public bool HasElectricity { get; set; }
    public bool HasWater { get; set; }
    public bool HasFuel { get; set; }

    [StringLength(50, ErrorMessage = "Section cannot exceed 50 characters")]
    public string? Section { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for berth response.
/// </summary>
public class BerthDto
{
    public Guid Id { get; set; }
    public string BerthNumber { get; set; } = string.Empty;
    public BerthType Type { get; set; }
    public string TypeDisplay { get; set; } = string.Empty;
    public BerthStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public decimal MaxLengthInMeters { get; set; }
    public decimal MaxWidthInMeters { get; set; }
    public decimal MaxDraftInMeters { get; set; }
    public decimal BasePricePerDay { get; set; }
    public decimal PricePerMonth { get; set; }
    public bool HasElectricity { get; set; }
    public bool HasWater { get; set; }
    public bool HasFuel { get; set; }
    public string? Section { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for berth list item (simplified).
/// </summary>
public class BerthListItemDto
{
    public Guid Id { get; set; }
    public string BerthNumber { get; set; } = string.Empty;
    public BerthType Type { get; set; }
    public string TypeDisplay { get; set; } = string.Empty;
    public BerthStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public decimal MaxLengthInMeters { get; set; }
    public decimal BasePricePerDay { get; set; }
    public string? Section { get; set; }
}

/// <summary>
/// DTO for berth availability check request.
/// </summary>
public class BerthAvailabilityRequest
{
    [Required(ErrorMessage = "Boat ID is required")]
    public Guid BoatId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    public BerthType? PreferredType { get; set; }
}

/// <summary>
/// DTO for available berth response.
/// </summary>
public class AvailableBerthDto
{
    public Guid Id { get; set; }
    public string BerthNumber { get; set; } = string.Empty;
    public BerthType Type { get; set; }
    public string TypeDisplay { get; set; } = string.Empty;
    public decimal MaxLengthInMeters { get; set; }
    public decimal MaxWidthInMeters { get; set; }
    public decimal MaxDraftInMeters { get; set; }
    public decimal BasePricePerDay { get; set; }
    public decimal PricePerMonth { get; set; }
    public bool HasElectricity { get; set; }
    public bool HasWater { get; set; }
    public bool HasFuel { get; set; }
    public string? Section { get; set; }
}

/// <summary>
/// DTO for paginated berth list.
/// </summary>
public class BerthListResponse
{
    public List<BerthListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

/// <summary>
/// DTO for berth statistics.
/// </summary>
public class BerthStatisticsDto
{
    public int TotalBerths { get; set; }
    public int AvailableBerths { get; set; }
    public int OccupiedBerths { get; set; }
    public int MaintenanceBerths { get; set; }
    public int ReservedBerths { get; set; }
}
