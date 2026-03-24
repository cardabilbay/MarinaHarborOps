using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.Boats;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for boat management operations.
/// Owners can manage their own boats. Admins can manage all boats.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.General)]
public class BoatsController : BaseApiController
{
    private readonly BoatService _boatService;

    public BoatsController(BoatService boatService)
    {
        _boatService = boatService;
    }

    /// <summary>
    /// Gets all boats (Admin only).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin}")]
    [ProducesResponseType(typeof(BoatListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<BoatListResponse>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _boatService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets a boat by ID.
    /// Owners can only see their own boats. Admins can see all.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(BoatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoatDto>> GetById(Guid id)
    {
        var boat = await _boatService.GetByIdAsync(id);
        if (boat == null)
        {
            return NotFound(new { Message = "Boat not found" });
        }

        // Owners can only see their own boats
        if (!IsAdmin && boat.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        return Ok(boat);
    }

    /// <summary>
    /// Gets the current user's boats.
    /// </summary>
    [HttpGet("my-boats")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(List<BoatListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BoatListItemDto>>> GetMyBoats()
    {
        var result = await _boatService.GetByOwnerAsync(CurrentUserId);
        return Ok(result);
    }

    /// <summary>
    /// Gets boats for a specific owner (Admin/Operator only).
    /// </summary>
    [HttpGet("owner/{ownerId:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(List<BoatListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BoatListItemDto>>> GetByOwner(Guid ownerId)
    {
        var result = await _boatService.GetByOwnerAsync(ownerId);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new boat.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(BoatDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BoatDto>> Create([FromBody] CreateBoatRequest request)
    {
        var (boat, error) = await _boatService.CreateAsync(CurrentUserId, request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = boat!.Id }, boat);
    }

    /// <summary>
    /// Updates a boat.
    /// Owners can only update their own boats. Admins can update all.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(BoatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoatDto>> Update(Guid id, [FromBody] UpdateBoatRequest request)
    {
        var (boat, error) = await _boatService.UpdateAsync(id, CurrentUserId, request);
        if (error != null)
        {
            return error == "Boat not found" 
                ? NotFound(new { Message = error }) 
                : BadRequest(new { Message = error });
        }

        return Ok(boat);
    }

    /// <summary>
    /// Deletes a boat.
    /// Owners can only delete their own boats. Admins can delete all.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _boatService.DeleteAsync(id, CurrentUserId);
        if (!success)
        {
            return error == "Boat not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Searches boats by name or registration number (Admin only).
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(BoatListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<BoatListResponse>> Search([FromQuery] string term, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _boatService.SearchAsync(term, page, pageSize);
        return Ok(result);
    }
}
