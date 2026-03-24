using System.ComponentModel.DataAnnotations;
using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.DTOs.TechnicalTeams;

/// <summary>
/// DTO for creating a technical team.
/// </summary>
public class CreateTechnicalTeamRequest
{
    [Required(ErrorMessage = "Team name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [StringLength(100, ErrorMessage = "Team leader name cannot exceed 100 characters")]
    public string? TeamLeader { get; set; }

    [StringLength(20, ErrorMessage = "Contact phone cannot exceed 20 characters")]
    public string? ContactPhone { get; set; }

    [StringLength(100, ErrorMessage = "Contact email cannot exceed 100 characters")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? ContactEmail { get; set; }

    [Range(1, 50, ErrorMessage = "Team size must be between 1 and 50")]
    public int TeamSize { get; set; } = 1;

    [StringLength(500, ErrorMessage = "Specializations cannot exceed 500 characters")]
    public string? Specializations { get; set; }
}

/// <summary>
/// DTO for updating a technical team.
/// </summary>
public class UpdateTechnicalTeamRequest
{
    [Required(ErrorMessage = "Team name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Availability status is required")]
    public TechnicalTeamAvailability Availability { get; set; }

    [StringLength(100, ErrorMessage = "Team leader name cannot exceed 100 characters")]
    public string? TeamLeader { get; set; }

    [StringLength(20, ErrorMessage = "Contact phone cannot exceed 20 characters")]
    public string? ContactPhone { get; set; }

    [StringLength(100, ErrorMessage = "Contact email cannot exceed 100 characters")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? ContactEmail { get; set; }

    [Range(1, 50, ErrorMessage = "Team size must be between 1 and 50")]
    public int TeamSize { get; set; }

    public bool IsActive { get; set; }

    [StringLength(500, ErrorMessage = "Specializations cannot exceed 500 characters")]
    public string? Specializations { get; set; }
}

/// <summary>
/// DTO for technical team response.
/// </summary>
public class TechnicalTeamDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TechnicalTeamAvailability Availability { get; set; }
    public string AvailabilityDisplay { get; set; } = string.Empty;
    public string? TeamLeader { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public int TeamSize { get; set; }
    public string? Specializations { get; set; }
    public bool IsActive { get; set; }
    public int ActiveRequestCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for technical team list item.
/// </summary>
public class TechnicalTeamListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TechnicalTeamAvailability Availability { get; set; }
    public string AvailabilityDisplay { get; set; } = string.Empty;
    public string? TeamLeader { get; set; }
    public int TeamSize { get; set; }
    public bool IsActive { get; set; }
    public int ActiveRequestCount { get; set; }
}

/// <summary>
/// DTO for technical team list response.
/// </summary>
public class TechnicalTeamListResponse
{
    public List<TechnicalTeamListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
}
