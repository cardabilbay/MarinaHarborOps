namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the status of a technical support request.
/// </summary>
public enum TechnicalRequestStatus
{
    /// <summary>
    /// Request submitted, awaiting operator review.
    /// </summary>
    PendingOperatorReview = 1,

    /// <summary>
    /// Operator approved, awaiting team assignment.
    /// </summary>
    ApprovedByOperator = 2,

    /// <summary>
    /// Operator rejected the request.
    /// </summary>
    RejectedByOperator = 3,

    /// <summary>
    /// Assigned to a technical team, awaiting their acceptance.
    /// </summary>
    AssignedToTeam = 4,

    /// <summary>
    /// Technical team accepted and is working on the request.
    /// </summary>
    InProgress = 5,

    /// <summary>
    /// Technical team completed the work.
    /// </summary>
    Completed = 6,

    /// <summary>
    /// Request was cancelled.
    /// </summary>
    Cancelled = 7
}
