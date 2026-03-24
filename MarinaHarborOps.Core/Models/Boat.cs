using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a boat or vessel registered in the marina system.
/// </summary>
public class Boat : BaseEntity
{
    /// <summary>
    /// Name of the boat/vessel.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Unique registration number of the vessel.
    /// </summary>
    public string RegistrationNumber { get; set; } = string.Empty;

    /// <summary>
    /// Type of the vessel.
    /// </summary>
    public BoatType Type { get; set; }

    /// <summary>
    /// Length of the vessel in meters.
    /// </summary>
    public decimal LengthInMeters { get; set; }

    /// <summary>
    /// Width/beam of the vessel in meters.
    /// </summary>
    public decimal WidthInMeters { get; set; }

    /// <summary>
    /// Draft/depth of the vessel in meters (how deep it sits in water).
    /// </summary>
    public decimal DraftInMeters { get; set; }

    /// <summary>
    /// Weight of the vessel in tonnes.
    /// </summary>
    public decimal? WeightInTonnes { get; set; }

    /// <summary>
    /// Year the vessel was built.
    /// </summary>
    public int? YearBuilt { get; set; }

    /// <summary>
    /// Manufacturer/brand of the vessel.
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Model of the vessel.
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Engine type (if applicable).
    /// </summary>
    public string? EngineType { get; set; }

    /// <summary>
    /// ID of the user who owns this boat.
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Navigation property to the owner.
    /// </summary>
    public AppUser Owner { get; set; } = null!;

    /// <summary>
    /// Navigation property for bookings associated with this boat.
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    /// <summary>
    /// Navigation property for service requests for this boat.
    /// </summary>
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    /// <summary>
    /// Navigation property for technical requests for this boat.
    /// </summary>
    public ICollection<TechnicalRequest> TechnicalRequests { get; set; } = new List<TechnicalRequest>();
}
