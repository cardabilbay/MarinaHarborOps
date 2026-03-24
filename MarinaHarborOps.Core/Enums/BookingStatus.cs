namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the status of a berthing booking.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking request submitted, awaiting operator approval.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Operator has approved the booking.
    /// </summary>
    Approved = 2,

    /// <summary>
    /// Operator has rejected the booking.
    /// </summary>
    Rejected = 3,

    /// <summary>
    /// Vessel is currently occupying the berth.
    /// </summary>
    Active = 4,

    /// <summary>
    /// Booking period has ended.
    /// </summary>
    Completed = 5,

    /// <summary>
    /// Booking was cancelled by the owner.
    /// </summary>
    Cancelled = 6
}
