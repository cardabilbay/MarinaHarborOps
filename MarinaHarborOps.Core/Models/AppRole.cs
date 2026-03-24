using Microsoft.AspNetCore.Identity;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a role in the marina operations system.
/// Uses ASP.NET Core Identity with GUID primary key.
/// </summary>
public class AppRole : IdentityRole<Guid>
{
    /// <summary>
    /// Description of the role.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates whether the role is a system role (cannot be deleted).
    /// </summary>
    public bool IsSystemRole { get; set; } = false;

    /// <summary>
    /// Date and time when the role was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date and time when the role was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
