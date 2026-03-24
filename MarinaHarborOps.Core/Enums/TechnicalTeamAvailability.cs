namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the availability status of a technical team.
/// </summary>
public enum TechnicalTeamAvailability
{
    /// <summary>
    /// Team is available for assignment.
    /// </summary>
    Available = 1,

    /// <summary>
    /// Team is currently working on a request.
    /// </summary>
    Busy = 2,

    /// <summary>
    /// Team is not available (off-duty, maintenance, etc.).
    /// </summary>
    Unavailable = 3
}
