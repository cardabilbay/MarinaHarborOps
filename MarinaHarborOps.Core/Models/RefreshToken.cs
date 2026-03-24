namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a refresh token for JWT authentication.
/// Stored in the database to enable token revocation and validation.
/// </summary>
public class RefreshToken : BaseEntity
{
    /// <summary>
    /// The refresh token value (hashed for security).
    /// </summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>
    /// The JWT ID (jti) of the access token this refresh token was issued with.
    /// Used to validate that the refresh request matches the original access token.
    /// </summary>
    public string JwtId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether this token has been revoked.
    /// </summary>
    public bool IsRevoked { get; set; } = false;

    /// <summary>
    /// Date and time when the token was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>
    /// Reason for revocation (e.g., "User logout", "Security breach", "Token rotation").
    /// </summary>
    public string? RevocationReason { get; set; }

    /// <summary>
    /// ID of the user who owns this refresh token.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Navigation property to the user.
    /// </summary>
    public AppUser User { get; set; } = null!;

    /// <summary>
    /// Date and time when the token expires.
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Date and time when the token was last used.
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// IP address from which the token was created.
    /// </summary>
    public string? CreatedByIp { get; set; }

    /// <summary>
    /// IP address from which the token was last used.
    /// </summary>
    public string? LastUsedByIp { get; set; }

    /// <summary>
    /// User agent string from the client that created this token.
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Indicates whether this token has expired.
    /// </summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>
    /// Indicates whether this token is active (not revoked and not expired).
    /// </summary>
    public bool IsActive => !IsRevoked && !IsExpired;
}
