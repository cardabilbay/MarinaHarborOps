using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a technical support request in the marina.
/// </summary>
public class TechnicalRequest : BaseEntity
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
    /// ID of the boat for which technical support is requested.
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
    /// Title/summary of the technical request.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the technical issue or request.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Type of technical service needed.
    /// </summary>
    public ServiceType ServiceType { get; set; } = ServiceType.TechnicalSupport;

    /// <summary>
    /// Current status of the request.
    /// </summary>
    public TechnicalRequestStatus Status { get; set; }

    /// <summary>
    /// Priority level (1-5, where 5 is highest).
    /// </summary>
    public int Priority { get; set; } = 3;

    /// <summary>
    /// Requested date/time for the service.
    /// </summary>
    public DateTime? RequestedDateTime { get; set; }

    /// <summary>
    /// ID of the operator who reviewed the request.
    /// </summary>
    public Guid? ReviewedByOperatorId { get; set; }

    /// <summary>
    /// Navigation property to the operator who reviewed.
    /// </summary>
    public AppUser? ReviewedByOperator { get; set; }

    /// <summary>
    /// Date/time when the operator reviewed the request.
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// Reason for rejection by operator (if applicable).
    /// </summary>
    public string? OperatorRejectionReason { get; set; }

    /// <summary>
    /// ID of the technical team assigned to this request.
    /// </summary>
    public Guid? AssignedTeamId { get; set; }

    /// <summary>
    /// Navigation property to the assigned technical team.
    /// </summary>
    public TechnicalTeam? AssignedTeam { get; set; }

    /// <summary>
    /// Date/time when the request was assigned to a team.
    /// </summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>
    /// ID of the operator who assigned the team.
    /// </summary>
    public Guid? AssignedByOperatorId { get; set; }

    /// <summary>
    /// Navigation property to the operator who assigned the team.
    /// </summary>
    public AppUser? AssignedByOperator { get; set; }

    /// <summary>
    /// Date/time when the team accepted the request.
    /// </summary>
    public DateTime? AcceptedAt { get; set; }

    /// <summary>
    /// Date/time when work started.
    /// </summary>
    public DateTime? WorkStartedAt { get; set; }

    /// <summary>
    /// Date/time when work was completed.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Estimated hours to complete the work.
    /// </summary>
    public decimal? EstimatedHours { get; set; }

    /// <summary>
    /// Actual hours spent on the work.
    /// </summary>
    public decimal? ActualHours { get; set; }

    /// <summary>
    /// Estimated cost for the work.
    /// </summary>
    public decimal? EstimatedCost { get; set; }

    /// <summary>
    /// Final cost for the work.
    /// </summary>
    public decimal FinalCost { get; set; }

    /// <summary>
    /// Payment status for this request.
    /// </summary>
    public PaymentStatus PaymentStatus { get; set; }

    /// <summary>
    /// Notes from the technical team.
    /// </summary>
    public string? TeamNotes { get; set; }

    /// <summary>
    /// Additional notes about the request.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Parts/materials used (JSON or text description).
    /// </summary>
    public string? PartsUsed { get; set; }
}
