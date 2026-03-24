using System.ComponentModel.DataAnnotations;
using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.DTOs.TechnicalRequests;

/// <summary>
/// DTO for creating a technical support request.
/// </summary>
public class CreateTechnicalRequestRequest
{
    [Required(ErrorMessage = "Boat ID is required")]
    public Guid BoatId { get; set; }

    public Guid? BookingId { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Service type is required")]
    public ServiceType ServiceType { get; set; } = ServiceType.TechnicalSupport;

    [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5")]
    public int Priority { get; set; } = 3;

    public DateTime? RequestedDateTime { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating a technical request.
/// </summary>
public class UpdateTechnicalRequestRequest
{
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5")]
    public int Priority { get; set; } = 3;

    public DateTime? RequestedDateTime { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for operator to review/approve a technical request.
/// </summary>
public class TechnicalRequestReviewRequest
{
    [Required(ErrorMessage = "Approved status is required")]
    public bool IsApproved { get; set; }

    [StringLength(500, ErrorMessage = "Rejection reason cannot exceed 500 characters")]
    public string? RejectionReason { get; set; }

    [Range(0, 100000, ErrorMessage = "Estimated cost must be between 0 and 100,000")]
    public decimal? EstimatedCost { get; set; }

    [Range(0, 1000, ErrorMessage = "Estimated hours must be between 0 and 1000")]
    public decimal? EstimatedHours { get; set; }
}

/// <summary>
/// DTO for operator to assign a team to a technical request.
/// </summary>
public class AssignTeamRequest
{
    [Required(ErrorMessage = "Team ID is required")]
    public Guid TeamId { get; set; }
}

/// <summary>
/// DTO for technical team to update request status.
/// </summary>
public class TechnicalRequestTeamUpdateRequest
{
    [Required(ErrorMessage = "Status is required")]
    public TechnicalRequestStatus Status { get; set; }

    [Range(0, 1000, ErrorMessage = "Actual hours must be between 0 and 1000")]
    public decimal? ActualHours { get; set; }

    [Range(0, 100000, ErrorMessage = "Final cost must be between 0 and 100,000")]
    public decimal? FinalCost { get; set; }

    [StringLength(1000, ErrorMessage = "Team notes cannot exceed 1000 characters")]
    public string? TeamNotes { get; set; }

    [StringLength(500, ErrorMessage = "Parts used cannot exceed 500 characters")]
    public string? PartsUsed { get; set; }
}

/// <summary>
/// DTO for technical request response.
/// </summary>
public class TechnicalRequestDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public Guid BoatId { get; set; }
    public string BoatName { get; set; } = string.Empty;
    public Guid? BookingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ServiceType ServiceType { get; set; }
    public string ServiceTypeDisplay { get; set; } = string.Empty;
    public TechnicalRequestStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public int Priority { get; set; }
    public string PriorityDisplay { get; set; } = string.Empty;
    public DateTime? RequestedDateTime { get; set; }

    // Review information
    public Guid? ReviewedByOperatorId { get; set; }
    public string? ReviewedByOperatorName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? OperatorRejectionReason { get; set; }

    // Assignment information
    public Guid? AssignedTeamId { get; set; }
    public string? AssignedTeamName { get; set; }
    public DateTime? AssignedAt { get; set; }
    public Guid? AssignedByOperatorId { get; set; }
    public string? AssignedByOperatorName { get; set; }

    // Work information
    public DateTime? AcceptedAt { get; set; }
    public DateTime? WorkStartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
    public decimal? EstimatedCost { get; set; }
    public decimal FinalCost { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusDisplay { get; set; } = string.Empty;

    public string? TeamNotes { get; set; }
    public string? Notes { get; set; }
    public string? PartsUsed { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for technical request list item.
/// </summary>
public class TechnicalRequestListItemDto
{
    public Guid Id { get; set; }
    public string BoatName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public TechnicalRequestStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public int Priority { get; set; }
    public string PriorityDisplay { get; set; } = string.Empty;
    public string? AssignedTeamName { get; set; }
    public DateTime? RequestedDateTime { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for paginated technical request list.
/// </summary>
public class TechnicalRequestListResponse
{
    public List<TechnicalRequestListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
