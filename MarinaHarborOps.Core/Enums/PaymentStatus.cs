namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the payment status of a booking or service.
/// </summary>
public enum PaymentStatus
{
    /// <summary>
    /// Payment is pending.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Payment has been completed.
    /// </summary>
    Paid = 2,

    /// <summary>
    /// Payment has been refunded.
    /// </summary>
    Refunded = 3,

    /// <summary>
    /// Payment has failed.
    /// </summary>
    Failed = 4,

    /// <summary>
    /// Payment is partially refunded.
    /// </summary>
    PartiallyRefunded = 5
}
