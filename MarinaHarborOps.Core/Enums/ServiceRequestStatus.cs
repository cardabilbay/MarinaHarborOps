namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the status of a service request.
/// </summary>
public enum ServiceRequestStatus
{
    /// <summary>
    /// Request submitted, awaiting processing.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Request is being processed.
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// Service has been completed.
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Request was cancelled.
    /// </summary>
    Cancelled = 4
}
