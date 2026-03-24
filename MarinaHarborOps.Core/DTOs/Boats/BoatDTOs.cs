using System.ComponentModel.DataAnnotations;
using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.DTOs.Boats;

/// <summary>
/// DTO for creating a new boat.
/// </summary>
public class CreateBoatRequest
{
    [Required(ErrorMessage = "Boat name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Registration number is required")]
    [StringLength(50, ErrorMessage = "Registration number cannot exceed 50 characters")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Boat type is required")]
    public BoatType Type { get; set; }

    [Required(ErrorMessage = "Length is required")]
    [Range(0.1, 500, ErrorMessage = "Length must be between 0.1 and 500 meters")]
    public decimal LengthInMeters { get; set; }

    [Required(ErrorMessage = "Width is required")]
    [Range(0.1, 100, ErrorMessage = "Width must be between 0.1 and 100 meters")]
    public decimal WidthInMeters { get; set; }

    [Required(ErrorMessage = "Draft is required")]
    [Range(0.1, 50, ErrorMessage = "Draft must be between 0.1 and 50 meters")]
    public decimal DraftInMeters { get; set; }

    [Range(0, 50000, ErrorMessage = "Weight must be between 0 and 50,000 tonnes")]
    public decimal? WeightInTonnes { get; set; }

    [Range(1800, 2100, ErrorMessage = "Year built must be a valid year")]
    public int? YearBuilt { get; set; }

    [StringLength(100, ErrorMessage = "Manufacturer cannot exceed 100 characters")]
    public string? Manufacturer { get; set; }

    [StringLength(100, ErrorMessage = "Model cannot exceed 100 characters")]
    public string? Model { get; set; }

    [StringLength(100, ErrorMessage = "Engine type cannot exceed 100 characters")]
    public string? EngineType { get; set; }
}

/// <summary>
/// DTO for updating an existing boat.
/// </summary>
public class UpdateBoatRequest
{
    [Required(ErrorMessage = "Boat name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Boat type is required")]
    public BoatType Type { get; set; }

    [Range(0.1, 500, ErrorMessage = "Length must be between 0.1 and 500 meters")]
    public decimal LengthInMeters { get; set; }

    [Range(0.1, 100, ErrorMessage = "Width must be between 0.1 and 100 meters")]
    public decimal WidthInMeters { get; set; }

    [Range(0.1, 50, ErrorMessage = "Draft must be between 0.1 and 50 meters")]
    public decimal DraftInMeters { get; set; }

    [Range(0, 50000, ErrorMessage = "Weight must be between 0 and 50,000 tonnes")]
    public decimal? WeightInTonnes { get; set; }

    [Range(1800, 2100, ErrorMessage = "Year built must be a valid year")]
    public int? YearBuilt { get; set; }

    [StringLength(100, ErrorMessage = "Manufacturer cannot exceed 100 characters")]
    public string? Manufacturer { get; set; }

    [StringLength(100, ErrorMessage = "Model cannot exceed 100 characters")]
    public string? Model { get; set; }

    [StringLength(100, ErrorMessage = "Engine type cannot exceed 100 characters")]
    public string? EngineType { get; set; }
}

/// <summary>
/// DTO for boat response.
/// </summary>
public class BoatDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public BoatType Type { get; set; }
    public string TypeDisplay { get; set; } = string.Empty;
    public decimal LengthInMeters { get; set; }
    public decimal WidthInMeters { get; set; }
    public decimal DraftInMeters { get; set; }
    public decimal? WeightInTonnes { get; set; }
    public int? YearBuilt { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? EngineType { get; set; }
    public Guid OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for boat list item (simplified).
/// </summary>
public class BoatListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public BoatType Type { get; set; }
    public string TypeDisplay { get; set; } = string.Empty;
    public decimal LengthInMeters { get; set; }
    public string OwnerName { get; set; } = string.Empty;
}

/// <summary>
/// DTO for paginated boat list.
/// </summary>
public class BoatListResponse
{
    public List<BoatListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
