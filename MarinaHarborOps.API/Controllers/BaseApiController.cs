using System.Security.Claims;
using MarinaHarborOps.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Base controller with common functionality for all API controllers.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Gets the current authenticated user's ID.
    /// </summary>
    protected Guid CurrentUserId
    {
        get
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
        }
    }

    /// <summary>
    /// Gets the current authenticated user's email.
    /// </summary>
    protected string CurrentUserEmail => User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

    /// <summary>
    /// Gets the current authenticated user's full name.
    /// </summary>
    protected string CurrentUserName => User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;

    /// <summary>
    /// Checks if the current user has a specific role.
    /// </summary>
    protected bool IsInRole(string role) => User.IsInRole(role);

    /// <summary>
    /// Checks if the current user is an admin.
    /// </summary>
    protected bool IsAdmin => User.IsInRole(RoleNames.Admin);

    /// <summary>
    /// Checks if the current user is an operator.
    /// </summary>
    protected bool IsOperator => User.IsInRole(RoleNames.Operator);

    /// <summary>
    /// Checks if the current user is a technical team member.
    /// </summary>
    protected bool IsTechnicalTeam => User.IsInRole(RoleNames.TechnicalTeam);

    /// <summary>
    /// Checks if the current user is an owner.
    /// </summary>
    protected bool IsOwner => User.IsInRole(RoleNames.Owner);
}
