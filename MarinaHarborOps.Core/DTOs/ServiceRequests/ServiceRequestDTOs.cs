using System.ComponentModel.DataAnnotations;
using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.DTOs.ServiceRequests;

/// <summary>
/// DTO for creating a service request (water, waste, fuel, etc.).
/// </summary>
public class CreateServiceRequestRequest
{
    [Required(ErrorMessage = "Boat ID is required")]
    public Guid BoatId { get; set; }

    public Guid? BookingId { get; set; }

    [Required(ErrorMessage = "Service type is required")]
    public ServiceType ServiceType { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    public DateTime? RequestedDateTime { get; set; }

    [Range(0, 100000, ErrorMessage = "Quantity must be between 0 and 100,000")]
    public decimal? Quantity { get; set; }

    [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters")]
    public string? Unit { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating a service request.
/// </summary>
public class UpdateServiceRequestRequest
{
    [Required(ErrorMessage = "Service type is required")]
    public ServiceType ServiceType { get; set; }

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    public DateTime? RequestedDateTime { get; set; }

    [Range(0, 100000, ErrorMessage = "Quantity must be between 0 and 100,000")]
    public decimal? Quantity { get; set; }

    [StringLength(20, ErrorMessage = "Unit cannot exceed 20 characters")]
    public string? Unit { get; set; }

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for operator to update service request status.
/// </summary>
public class ServiceRequestStatusUpdateRequest
{
    [Required(ErrorMessage = "Status is required")]
    public ServiceRequestStatus Status { get; set; }

    [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100,000")]
    public decimal? Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Quantity must be between 0 and 100,000")]
    public decimal? ActualQuantity { get; set; }

    [StringLength(500, ErrorMessage = "Operator notes cannot exceed 500 characters")]
    public string? OperatorNotes { get; set; }
}

/// <summary>
/// DTO for service request response.
/// </summary>
public class ServiceRequestDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public Guid BoatId { get; set; }
    public string BoatName { get; set; } = string.Empty;
    public Guid? BookingId { get; set; }
    public ServiceType ServiceType { get; set; }
    public string ServiceTypeDisplay { get; set; } = string.Empty;
    public ServiceRequestStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? RequestedDateTime { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal Price { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusDisplay { get; set; } = string.Empty;
    public decimal? Quantity { get; set; }
    public string? Unit { get; set; }
    public string? Notes { get; set; }
    public string? OperatorNotes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for service request list item.
/// </summary>
public class ServiceRequestListItemDto
{
    public Guid Id { get; set; }
    public string BoatName { get; set; } = string.Empty;
    public ServiceType ServiceType { get; set; }
    public string ServiceTypeDisplay { get; set; } = string.Empty;
    public ServiceRequestStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public DateTime? RequestedDateTime { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for paginated service request list.
/// </summary>
public class ServiceRequestListResponse
{
    public List<ServiceRequestListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
