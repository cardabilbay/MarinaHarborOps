using Microsoft.AspNetCore.Identity;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a user in the marina operations system.
/// Uses ASP.NET Core Identity with GUID primary key.
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    /// <summary>
    /// User's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// User's full name (computed from FirstName and LastName).
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Alternative phone number for emergencies.
    /// </summary>
    public string? EmergencyPhoneNumber { get; set; }

    /// <summary>
    /// User's address.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// User's city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// User's country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// User's postal/zip code.
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Indicates whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date and time when the user was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date and time when the user was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Date and time of the last login.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Profile picture URL.
    /// </summary>
    public string? ProfilePictureUrl { get; set; }

    /// <summary>
    /// Company or organization name (for business accounts).
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// Tax identification number (for business accounts).
    /// </summary>
    public string? TaxId { get; set; }

    /// <summary>
    /// Additional notes about the user.
    /// </summary>
    public string? Notes { get; set; }

    // Navigation properties
    /// <summary>
    /// Navigation property for boats owned by this user.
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

    /// <summary>
    /// Navigation property for refresh tokens issued to this user.
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
