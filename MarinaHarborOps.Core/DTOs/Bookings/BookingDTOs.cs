using System.ComponentModel.DataAnnotations;
using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.DTOs.Bookings;

/// <summary>
/// DTO for creating a new booking.
/// </summary>
public class CreateBookingRequest
{
    [Required(ErrorMessage = "Boat ID is required")]
    public Guid BoatId { get; set; }

    [Required(ErrorMessage = "Berth ID is required")]
    public Guid BerthId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Duration in months for long-term stays (6 or 12 months for discount eligibility).
    /// </summary>
    [Range(1, 24, ErrorMessage = "Duration must be between 1 and 24 months")]
    public int? DurationInMonths { get; set; }

    [Range(1, 50, ErrorMessage = "Number of occupants must be between 1 and 50")]
    public int? NumberOfOccupants { get; set; }

    [StringLength(20, ErrorMessage = "Contact phone cannot exceed 20 characters")]
    public string? ContactPhone { get; set; }

    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating a booking (limited fields).
/// </summary>
public class UpdateBookingRequest
{
    [Range(1, 50, ErrorMessage = "Number of occupants must be between 1 and 50")]
    public int? NumberOfOccupants { get; set; }

    [StringLength(20, ErrorMessage = "Contact phone cannot exceed 20 characters")]
    public string? ContactPhone { get; set; }

    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for operator to approve/reject a booking.
/// </summary>
public class BookingApprovalRequest
{
    [Required(ErrorMessage = "Approved status is required")]
    public bool IsApproved { get; set; }

    [StringLength(500, ErrorMessage = "Rejection reason cannot exceed 500 characters")]
    public string? RejectionReason { get; set; }
}

/// <summary>
/// DTO for booking response with pricing details.
/// </summary>
public class BookingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public Guid BoatId { get; set; }
    public string BoatName { get; set; } = string.Empty;
    public string BoatRegistrationNumber { get; set; } = string.Empty;
    public Guid BerthId { get; set; }
    public string BerthNumber { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? DurationInMonths { get; set; }
    public int NumberOfDays { get; set; }
    public BookingStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;

    // Pricing information
    public decimal BasePrice { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public string Currency { get; set; } = "USD";

    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusDisplay { get; set; } = string.Empty;

    // Approval information
    public Guid? ApprovedByOperatorId { get; set; }
    public string? ApprovedByOperatorName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }

    public int? NumberOfOccupants { get; set; }
    public string? ContactPhone { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for booking list item (simplified).
/// </summary>
public class BookingListItemDto
{
    public Guid Id { get; set; }
    public string BoatName { get; set; } = string.Empty;
    public string BerthNumber { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public BookingStatus Status { get; set; }
    public string StatusDisplay { get; set; } = string.Empty;
    public decimal FinalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for booking price calculation request (before creating booking).
/// </summary>
public class BookingPriceRequest
{
    [Required(ErrorMessage = "Boat ID is required")]
    public Guid BoatId { get; set; }

    [Required(ErrorMessage = "Berth ID is required")]
    public Guid BerthId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    [Range(1, 24, ErrorMessage = "Duration must be between 1 and 24 months")]
    public int? DurationInMonths { get; set; }
}

/// <summary>
/// DTO for booking price calculation response.
/// </summary>
public class BookingPriceResponse
{
    public decimal BasePrice { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public string Currency { get; set; } = "USD";
    public int NumberOfDays { get; set; }
    public bool IsEligibleForDiscount { get; set; }
    public string? DiscountReason { get; set; }
}

/// <summary>
/// DTO for paginated booking list.
/// </summary>
public class BookingListResponse
{
    public List<BookingListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
