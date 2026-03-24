using System.ComponentModel.DataAnnotations;

namespace MarinaHarborOps.Core.DTOs;

/// <summary>
/// Request DTO for user login.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// User's email address.
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's password.
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Response DTO for successful login.
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// JWT access token.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Refresh token for obtaining new access tokens.
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Token type (typically "Bearer").
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Access token expiration time in seconds.
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Basic user information.
    /// </summary>
    public UserInfo User { get; set; } = null!;
}

/// <summary>
/// Request DTO for refreshing tokens.
/// Requires both access token (from Authorization header) and refresh token.
/// </summary>
public class RefreshRequest
{
    /// <summary>
    /// The refresh token.
    /// </summary>
    [Required(ErrorMessage = "Refresh token is required")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// Response DTO for token refresh.
/// </summary>
public class RefreshResponse
{
    /// <summary>
    /// New JWT access token.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// New refresh token (old one is revoked).
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Token type (typically "Bearer").
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Access token expiration time in seconds.
    /// </summary>
    public int ExpiresIn { get; set; }
}

/// <summary>
/// Request DTO for logout (revoking refresh token).
/// </summary>
public class LogoutRequest
{
    /// <summary>
    /// The refresh token to revoke.
    /// </summary>
    [Required(ErrorMessage = "Refresh token is required")]
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// Basic user information included in responses.
/// </summary>
public class UserInfo
{
    /// <summary>
    /// User's unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// User's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// User's full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User's phone number.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// User's roles.
    /// </summary>
    public List<string> Roles { get; set; } = new();

    /// <summary>
    /// Whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// Detailed user profile information.
/// </summary>
public class UserProfile : UserInfo
{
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
    /// Profile picture URL.
    /// </summary>
    public string? ProfilePictureUrl { get; set; }

    /// <summary>
    /// Company or organization name.
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// Date and time when the user was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date and time of the last login.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
}

/// <summary>
/// Response DTO for authentication errors.
/// </summary>
public class AuthErrorResponse
{
    /// <summary>
    /// Error code for programmatic handling.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable error message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Additional details about the error.
    /// </summary>
    public Dictionary<string, string[]>? Errors { get; set; }
}
