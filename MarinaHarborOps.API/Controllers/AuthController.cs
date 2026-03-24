using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.Auth;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for authentication operations.
/// Uses strict rate limiting to protect against brute force attacks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.AuthStrict)]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user and returns access and refresh tokens.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <returns>Login response with tokens and user info.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new AuthErrorResponse
            {
                Code = "VALIDATION_ERROR",
                Message = "Invalid request data",
                Errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray())
            });
        }

        var ipAddress = GetClientIpAddress();
        var userAgent = Request.Headers.UserAgent.ToString();

        var (response, error) = await _authService.LoginAsync(request, ipAddress, userAgent);

        if (error != null)
        {
            _logger.LogWarning("Login failed for email {Email}: {Error}", request.Email, error);
            return Unauthorized(new AuthErrorResponse
            {
                Code = "LOGIN_FAILED",
                Message = error
            });
        }

        _logger.LogInformation("User {UserId} logged in successfully", response!.User.Id);
        return Ok(response);
    }

    /// <summary>
    /// Refreshes tokens using both the access token (from Authorization header) and refresh token.
    /// </summary>
    /// <param name="request">Refresh token request.</param>
    /// <returns>New access and refresh tokens.</returns>
    /// <remarks>
    /// This endpoint requires both:
    /// 1. The expired access token in the Authorization header (Bearer token)
    /// 2. The refresh token in the request body
    /// 
    /// This approach is more secure than refresh-by-refresh-token-only because:
    /// - It binds the refresh token to a specific access token
    /// - It prevents refresh token theft attacks where a stolen refresh token could be used independently
    /// - The JWT ID (jti) in the access token must match the one stored with the refresh token
    /// </remarks>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new AuthErrorResponse
            {
                Code = "VALIDATION_ERROR",
                Message = "Invalid request data",
                Errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray())
            });
        }

        // Get the access token from the Authorization header
        var authorizationHeader = Request.Headers.Authorization.ToString();
        if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Unauthorized(new AuthErrorResponse
            {
                Code = "MISSING_ACCESS_TOKEN",
                Message = "Access token is required in the Authorization header"
            });
        }

        var accessToken = authorizationHeader.Substring("Bearer ".Length).Trim();

        var ipAddress = GetClientIpAddress();
        var userAgent = Request.Headers.UserAgent.ToString();

        var (response, error) = await _authService.RefreshTokenAsync(accessToken, request.RefreshToken, ipAddress, userAgent);

        if (error != null)
        {
            _logger.LogWarning("Token refresh failed: {Error}", error);
            return Unauthorized(new AuthErrorResponse
            {
                Code = "REFRESH_FAILED",
                Message = error
            });
        }

        _logger.LogInformation("Token refreshed successfully");
        return Ok(response);
    }

    /// <summary>
    /// Revokes a refresh token (logout).
    /// </summary>
    /// <param name="request">Logout request with refresh token.</param>
    /// <returns>Success or error response.</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new AuthErrorResponse
            {
                Code = "VALIDATION_ERROR",
                Message = "Invalid request data"
            });
        }

        var ipAddress = GetClientIpAddress();

        var (success, error) = await _authService.LogoutAsync(request.RefreshToken, ipAddress);

        if (!success)
        {
            return BadRequest(new AuthErrorResponse
            {
                Code = "LOGOUT_FAILED",
                Message = error ?? "Failed to logout"
            });
        }

        _logger.LogInformation("User logged out successfully");
        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Gets the current authenticated user's profile.
    /// </summary>
    /// <returns>User profile information.</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(AuthErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new AuthErrorResponse
            {
                Code = "INVALID_TOKEN",
                Message = "Invalid access token"
            });
        }

        var profile = await _authService.GetUserProfileAsync(userId);
        if (profile == null)
        {
            return NotFound(new AuthErrorResponse
            {
                Code = "USER_NOT_FOUND",
                Message = "User not found"
            });
        }

        return Ok(profile);
    }

    /// <summary>
    /// Gets the client's IP address from the request.
    /// </summary>
    private string? GetClientIpAddress()
    {
        // Check for forwarded headers first (behind proxy/load balancer)
        var forwardedFor = Request.Headers["X-Forwarded-For"].ToString();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            // Take the first IP if there are multiple
            var ip = forwardedFor.Split(',').FirstOrDefault()?.Trim();
            if (!string.IsNullOrEmpty(ip))
            {
                return ip;
            }
        }

        // Fall back to remote IP
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }
}
