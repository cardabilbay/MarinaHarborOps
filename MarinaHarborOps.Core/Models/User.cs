using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a user in the marina operations system.
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// User's email address (used for login).
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Hashed password for authentication.
    /// </summary>
    public required string PasswordHash { get; set; }

    /// <summary>
    /// User's first name.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// User's last name.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// User's phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// User's role in the system.
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Indicates whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property for boats owned by this user (if Owner role).
    /// </summary>
    public ICollection<Boat> Boats { get; set; } = new List<Boat>();

    /// <summary>
    /// Navigation property for bookings made by this user.
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    /// <summary>
    /// Navigation property for service requests made by this user.
    /// </summary>
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    /// <summary>
    /// Navigation property for technical requests made by this user.
    /// </summary>
    public ICollection<TechnicalRequest> TechnicalRequests { get; set; } = new List<TechnicalRequest>();
}
