namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the availability status of a berth.
/// </summary>
public enum BerthStatus
{
    /// <summary>
    /// Berth is available for booking.
    /// </summary>
    Available = 1,

    /// <summary>
    /// Berth is currently occupied.
    /// </summary>
    Occupied = 2,

    /// <summary>
    /// Berth is reserved for a future booking.
    /// </summary>
    Reserved = 3,

    /// <summary>
    /// Berth is under maintenance.
    /// </summary>
    Maintenance = 4,

    /// <summary>
    /// Berth is not available for use.
    /// </summary>
    Unavailable = 5
}
