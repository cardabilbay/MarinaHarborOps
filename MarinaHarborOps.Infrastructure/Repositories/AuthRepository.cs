using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for authentication-related database operations.
/// </summary>
public class AuthRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public AuthRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a user by email address.
    /// </summary>
    public async Task<AppUser?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == email.ToUpperInvariant());
    }

    /// <summary>
    /// Gets a user by ID.
    /// </summary>
    public async Task<AppUser?> GetUserByIdAsync(Guid userId)
    {
        return await _context.Users.FindAsync(userId);
    }

    /// <summary>
    /// Gets user roles.
    /// </summary>
    public async Task<List<string>> GetUserRolesAsync(Guid userId)
    {
        var roles = await (from ur in _context.UserRoles
                           join r in _context.Roles on ur.RoleId equals r.Id
                           where ur.UserId == userId
                           select r.Name ?? string.Empty)
                          .ToListAsync();

        return roles;
    }

    /// <summary>
    /// Updates the user's last login time.
    /// </summary>
    public async Task UpdateLastLoginAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Creates a new refresh token and returns the plain token value.
    /// </summary>
    public async Task<(RefreshToken Entity, string PlainToken)> CreateRefreshTokenAsync(
        Guid userId,
        string jwtId,
        string? ipAddress,
        string? userAgent,
        int expirationDays)
    {
        // Generate a secure random token
        var plainToken = GenerateSecureToken();
        var tokenHash = HashToken(plainToken);

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            TokenHash = tokenHash,
            JwtId = jwtId,
            UserId = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
            CreatedByIp = ipAddress,
            UserAgent = userAgent,
            CreatedAt = DateTime.UtcNow
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();

        return (refreshToken, plainToken);
    }

    /// <summary>
    /// Gets a refresh token by its plain value.
    /// </summary>
    public async Task<RefreshToken?> GetRefreshTokenAsync(string plainToken)
    {
        var tokenHash = HashToken(plainToken);
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
    }

    /// <summary>
    /// Validates a refresh token for a specific user and JWT ID.
    /// </summary>
    public async Task<RefreshToken?> ValidateRefreshTokenAsync(string plainToken, Guid userId, string jwtId)
    {
        var tokenHash = HashToken(plainToken);
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt =>
                rt.TokenHash == tokenHash &&
                rt.UserId == userId &&
                rt.JwtId == jwtId &&
                !rt.IsRevoked &&
                rt.ExpiresAt > DateTime.UtcNow);
    }

    /// <summary>
    /// Revokes a refresh token.
    /// </summary>
    public async Task<bool> RevokeRefreshTokenAsync(string plainToken, string? reason = null, string? revokedByIp = null)
    {
        var tokenHash = HashToken(plainToken);
        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (refreshToken == null || refreshToken.IsRevoked)
        {
            return false;
        }

        refreshToken.IsRevoked = true;
        refreshToken.RevokedAt = DateTime.UtcNow;
        refreshToken.RevocationReason = reason ?? "Token revoked";
        refreshToken.LastUsedByIp = revokedByIp;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Revokes all refresh tokens for a user.
    /// </summary>
    public async Task<int> RevokeAllUserTokensAsync(Guid userId, string? reason = null)
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            token.RevocationReason = reason ?? "All sessions revoked";
        }

        await _context.SaveChangesAsync();
        return tokens.Count;
    }

    /// <summary>
    /// Updates refresh token usage information.
    /// </summary>
    public async Task UpdateTokenUsageAsync(string plainToken, string? ipAddress)
    {
        var tokenHash = HashToken(plainToken);
        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

        if (refreshToken != null)
        {
            refreshToken.LastUsedAt = DateTime.UtcNow;
            refreshToken.LastUsedByIp = ipAddress;
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Generates a cryptographically secure random token.
    /// </summary>
    private static string GenerateSecureToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
    }

    /// <summary>
    /// Hashes a token for secure storage.
    /// </summary>
    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
