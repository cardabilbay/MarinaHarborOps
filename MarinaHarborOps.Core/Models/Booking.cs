using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a berthing booking/reservation in the marina.
/// </summary>
public class Booking : BaseEntity
{
    /// <summary>
    /// ID of the user who made the booking.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Navigation property to the user who made the booking.
    /// </summary>
    public AppUser User { get; set; } = null!;

    /// <summary>
    /// ID of the boat being booked for.
    /// </summary>
    public Guid BoatId { get; set; }

    /// <summary>
    /// Navigation property to the boat.
    /// </summary>
    public Boat Boat { get; set; } = null!;

    /// <summary>
    /// ID of the berth being booked.
    /// </summary>
    public Guid BerthId { get; set; }

    /// <summary>
    /// Navigation property to the berth.
    /// </summary>
    public Berth Berth { get; set; } = null!;

    /// <summary>
    /// Start date of the booking.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// End date of the booking.
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Duration of the booking in months (for long-term stays).
    /// </summary>
    public int? DurationInMonths { get; set; }

    /// <summary>
    /// Current status of the booking.
    /// </summary>
    public BookingStatus Status { get; set; }

    /// <summary>
    /// Base price calculated for the booking.
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// Discount percentage applied (e.g., 10 for 6 months, 20 for 12 months).
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// Discount amount in currency.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Final price after discount.
    /// </summary>
    public decimal FinalPrice { get; set; }

    /// <summary>
    /// Payment status of the booking.
    /// </summary>
    public PaymentStatus PaymentStatus { get; set; }

    /// <summary>
    /// ID of the operator who approved/rejected the booking.
    /// </summary>
    public Guid? ApprovedByOperatorId { get; set; }

    /// <summary>
    /// Navigation property to the operator who approved/rejected.
    /// </summary>
    public AppUser? ApprovedByOperator { get; set; }

    /// <summary>
    /// Date and time when the booking was approved/rejected.
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Reason for rejection (if applicable).
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Additional notes or special requests.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Number of occupants on the vessel.
    /// </summary>
    public int? NumberOfOccupants { get; set; }

    /// <summary>
    /// Contact phone number during the stay.
    /// </summary>
    public string? ContactPhone { get; set; }
}
