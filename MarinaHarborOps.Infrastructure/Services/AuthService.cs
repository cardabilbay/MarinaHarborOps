using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MarinaHarborOps.Core.DTOs.Auth;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for handling authentication operations.
/// </summary>
public class AuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly AuthRepository _authRepository;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        AuthRepository authRepository,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _authRepository = authRepository;
        _jwtSettings = jwtSettings.Value;
    }

    /// <summary>
    /// Authenticates a user and returns tokens.
    /// </summary>
    public async Task<(LoginResponse? Response, string? Error)> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        string? userAgent)
    {
        // Find user by email
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return (null, "Invalid email or password");
        }

        // Check if user is active
        if (!user.IsActive)
        {
            return (null, "Account is disabled. Please contact administrator.");
        }

        // Verify password
        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
            {
                return (null, "Account is locked out. Please try again later.");
            }
            return (null, "Invalid email or password");
        }

        // Get user roles
        var roles = await _userManager.GetRolesAsync(user);

        // Generate tokens
        var jwtId = Guid.NewGuid().ToString();
        var accessToken = GenerateAccessToken(user, roles, jwtId);
        var (refreshTokenEntity, refreshToken) = await _authRepository.CreateRefreshTokenAsync(
            user.Id,
            jwtId,
            ipAddress,
            userAgent,
            _jwtSettings.RefreshTokenExpirationDays);

        // Update last login
        await _authRepository.UpdateLastLoginAsync(user.Id);

        var response = new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60,
            User = MapToUserInfo(user, roles.ToList())
        };

        return (response, null);
    }

    /// <summary>
    /// Refreshes tokens using both the expired access token and refresh token.
    /// </summary>
    public async Task<(RefreshResponse? Response, string? Error)> RefreshTokenAsync(
        string expiredAccessToken,
        string refreshToken,
        string? ipAddress,
        string? userAgent)
    {
        // Validate and extract claims from the expired access token
        ClaimsPrincipal? principal;
        Guid userId;
        string oldJwtId;

        try
        {
            principal = GetPrincipalFromExpiredToken(expiredAccessToken);
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var jwtIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(jwtIdClaim))
            {
                return (null, "Invalid access token");
            }

            userId = Guid.Parse(userIdClaim);
            oldJwtId = jwtIdClaim;
        }
        catch (Exception)
        {
            return (null, "Invalid access token");
        }

        // Validate the refresh token
        var storedRefreshToken = await _authRepository.ValidateRefreshTokenAsync(refreshToken, userId, oldJwtId);
        if (storedRefreshToken == null)
        {
            return (null, "Invalid or expired refresh token");
        }

        // Get user and roles
        var user = storedRefreshToken.User;
        if (!user.IsActive)
        {
            return (null, "Account is disabled");
        }

        var roles = await _userManager.GetRolesAsync(user);

        // Revoke the old refresh token
        await _authRepository.RevokeRefreshTokenAsync(refreshToken, "Token rotated", ipAddress);

        // Generate new tokens
        var newJwtId = Guid.NewGuid().ToString();
        var newAccessToken = GenerateAccessToken(user, roles, newJwtId);
        var (newRefreshTokenEntity, newRefreshToken) = await _authRepository.CreateRefreshTokenAsync(
            user.Id,
            newJwtId,
            ipAddress,
            userAgent,
            _jwtSettings.RefreshTokenExpirationDays);

        var response = new RefreshResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = _jwtSettings.AccessTokenExpirationMinutes * 60
        };

        return (response, null);
    }

    /// <summary>
    /// Revokes a refresh token (logout).
    /// </summary>
    public async Task<(bool Success, string? Error)> LogoutAsync(string refreshToken, string? ipAddress)
    {
        var result = await _authRepository.RevokeRefreshTokenAsync(refreshToken, "User logout", ipAddress);
        if (!result)
        {
            return (false, "Invalid or already revoked refresh token");
        }
        return (true, null);
    }

    /// <summary>
    /// Gets the current user's profile.
    /// </summary>
    public async Task<UserProfileDto?> GetUserProfileAsync(Guid userId)
    {
        var user = await _authRepository.GetUserByIdAsync(userId);
        if (user == null)
        {
            return null;
        }

        var roles = await _authRepository.GetUserRolesAsync(userId);
        return EntityMappers.ToUserProfileDto(user, roles);
    }

    /// <summary>
    /// Generates a JWT access token.
    /// </summary>
    private string GenerateAccessToken(AppUser user, IList<string> roles, string jwtId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(JwtRegisteredClaimNames.Jti, jwtId),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        // Add roles as claims
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Extracts claims from an expired access token.
    /// </summary>
    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = false, // Allow expired tokens
            ValidIssuer = _jwtSettings.Issuer,
            ValidAudience = _jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)),
            ClockSkew = TimeSpan.Zero
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase))
        {
            throw new SecurityTokenException("Invalid token");
        }

        return principal;
    }

    /// <summary>
    /// Maps an AppUser to UserDto.
    /// </summary>
    private static UserDto MapToUserInfo(AppUser user, List<string> roles)
    {
        return EntityMappers.ToUserDto(user, roles);
    }
}

/// <summary>
/// JWT configuration settings.
/// </summary>
public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
