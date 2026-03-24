using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a service request (water filling, waste disposal, etc.).
/// </summary>
public class ServiceRequest : BaseEntity
{
    /// <summary>
    /// ID of the user who made the request.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Navigation property to the user who made the request.
    /// </summary>
    public AppUser User { get; set; } = null!;

    /// <summary>
    /// ID of the boat for which the service is requested.
    /// </summary>
    public Guid BoatId { get; set; }

    /// <summary>
    /// Navigation property to the boat.
    /// </summary>
    public Boat Boat { get; set; } = null!;

    /// <summary>
    /// ID of the booking associated with this request (if applicable).
    /// </summary>
    public Guid? BookingId { get; set; }

    /// <summary>
    /// Navigation property to the booking.
    /// </summary>
    public Booking? Booking { get; set; }

    /// <summary>
    /// Type of service being requested.
    /// </summary>
    public ServiceType ServiceType { get; set; }

    /// <summary>
    /// Current status of the request.
    /// </summary>
    public ServiceRequestStatus Status { get; set; }

    /// <summary>
    /// Description of the service request.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Requested date/time for the service.
    /// </summary>
    public DateTime? RequestedDateTime { get; set; }

    /// <summary>
    /// Date/time when the service was started.
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// Date/time when the service was completed.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Price for the service.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Payment status for this service.
    /// </summary>
    public PaymentStatus PaymentStatus { get; set; }

    /// <summary>
    /// Quantity of service (e.g., liters of water, kg of waste).
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// Unit of measurement for the quantity.
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// Additional notes about the request.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Notes from the operator/marina staff.
    /// </summary>
    public string? OperatorNotes { get; set; }
}
