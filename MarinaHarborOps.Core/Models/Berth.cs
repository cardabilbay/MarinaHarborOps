using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a berth (dock space) in the marina.
/// </summary>
public class Berth : BaseEntity
{
    /// <summary>
    /// Unique identifier/code for the berth (e.g., "A-01", "B-15").
    /// </summary>
    public string BerthNumber { get; set; } = string.Empty;

    /// <summary>
    /// Type/size category of the berth.
    /// </summary>
    public BerthType Type { get; set; }

    /// <summary>
    /// Current status of the berth.
    /// </summary>
    public BerthStatus Status { get; set; }

    /// <summary>
    /// Maximum length of vessel that can be accommodated (in meters).
    /// </summary>
    public decimal MaxLengthInMeters { get; set; }

    /// <summary>
    /// Maximum width of vessel that can be accommodated (in meters).
    /// </summary>
    public decimal MaxWidthInMeters { get; set; }

    /// <summary>
    /// Maximum draft/depth of vessel that can be accommodated (in meters).
    /// </summary>
    public decimal MaxDraftInMeters { get; set; }

    /// <summary>
    /// Base price per day for this berth.
    /// </summary>
    public decimal BasePricePerDay { get; set; }

    /// <summary>
    /// Price per month for this berth.
    /// </summary>
    public decimal PricePerMonth { get; set; }

    /// <summary>
    /// Whether the berth has electricity connection.
    /// </summary>
    public bool HasElectricity { get; set; }

    /// <summary>
    /// Whether the berth has water connection.
    /// </summary>
    public bool HasWater { get; set; }

    /// <summary>
    /// Whether the berth has fuel connection.
    /// </summary>
    public bool HasFuel { get; set; }

    /// <summary>
    /// Additional notes about the berth.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Section/dock where this berth is located.
    /// </summary>
    public string? Section { get; set; }

    /// <summary>
    /// Navigation property for bookings associated with this berth.
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
