using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.TechnicalTeams;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for technical team management.
/// Admin can manage all teams. Operator can view teams for assignment.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.Relaxed)]
public class TechnicalTeamsController : BaseApiController
{
    private readonly TechnicalTeamService _technicalTeamService;

    public TechnicalTeamsController(TechnicalTeamService technicalTeamService)
    {
        _technicalTeamService = technicalTeamService;
    }

    /// <summary>
    /// Gets all technical teams.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator},{RoleNames.TechnicalTeam}")]
    [ProducesResponseType(typeof(TechnicalTeamListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TechnicalTeamListResponse>> GetAll()
    {
        var result = await _technicalTeamService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets a technical team by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator},{RoleNames.TechnicalTeam}")]
    [ProducesResponseType(typeof(TechnicalTeamDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalTeamDto>> GetById(Guid id)
    {
        var team = await _technicalTeamService.GetByIdAsync(id);
        if (team == null)
        {
            return NotFound(new { Message = "Technical team not found" });
        }

        return Ok(team);
    }

    /// <summary>
    /// Gets available teams for assignment.
    /// </summary>
    [HttpGet("available")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(List<TechnicalTeamListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TechnicalTeamListItemDto>>> GetAvailable()
    {
        var result = await _technicalTeamService.GetAvailableTeamsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets teams by availability status.
    /// </summary>
    [HttpGet("availability/{availability}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(List<TechnicalTeamListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TechnicalTeamListItemDto>>> GetByAvailability(TechnicalTeamAvailability availability)
    {
        var result = await _technicalTeamService.GetByAvailabilityAsync(availability);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new technical team (Admin only).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(TechnicalTeamDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TechnicalTeamDto>> Create([FromBody] CreateTechnicalTeamRequest request)
    {
        var (team, error) = await _technicalTeamService.CreateAsync(request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = team!.Id }, team);
    }

    /// <summary>
    /// Updates a technical team (Admin only).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(TechnicalTeamDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalTeamDto>> Update(Guid id, [FromBody] UpdateTechnicalTeamRequest request)
    {
        var (team, error) = await _technicalTeamService.UpdateAsync(id, request);
        if (error != null)
        {
            return error == "Team not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(team);
    }

    /// <summary>
    /// Updates team availability status (Admin/Operator).
    /// </summary>
    [HttpPatch("{id:guid}/availability")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAvailability(Guid id, [FromBody] TechnicalTeamAvailability availability)
    {
        var (success, error) = await _technicalTeamService.UpdateAvailabilityAsync(id, availability);
        if (!success)
        {
            return error == "Team not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Deactivates a technical team (Admin only).
    /// </summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var (success, error) = await _technicalTeamService.DeactivateAsync(id);
        if (!success)
        {
            return error == "Team not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Activates a technical team (Admin only).
    /// </summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(Guid id)
    {
        var (success, error) = await _technicalTeamService.ActivateAsync(id);
        if (!success)
        {
            return NotFound(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes a technical team (Admin only).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _technicalTeamService.DeleteAsync(id);
        if (!success)
        {
            return error == "Team not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }
}
