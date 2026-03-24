using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.Berths;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for berth management operations.
/// All authenticated users can view berths. Admin/Operator can manage.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.Relaxed)]
public class BerthsController : BaseApiController
{
    private readonly BerthService _berthService;

    public BerthsController(BerthService berthService)
    {
        _berthService = berthService;
    }

    /// <summary>
    /// Gets all berths with pagination.
    /// </summary>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(BerthListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<BerthListResponse>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _berthService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets a berth by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(BerthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BerthDto>> GetById(Guid id)
    {
        var berth = await _berthService.GetByIdAsync(id);
        if (berth == null)
        {
            return NotFound(new { Message = "Berth not found" });
        }

        return Ok(berth);
    }

    /// <summary>
    /// Gets berth statistics.
    /// </summary>
    [HttpGet("statistics")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BerthStatisticsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BerthStatisticsDto>> GetStatistics()
    {
        var result = await _berthService.GetStatisticsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets berths by status.
    /// </summary>
    [HttpGet("status/{status}")]
    [Authorize]
    [ProducesResponseType(typeof(List<BerthListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BerthListItemDto>>> GetByStatus(BerthStatus status)
    {
        var result = await _berthService.GetByStatusAsync(status);
        return Ok(result);
    }

    /// <summary>
    /// Finds available berths for a boat during a specific period.
    /// Returns available berths that can accommodate the boat.
    /// </summary>
    [HttpPost("find-available")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(List<AvailableBerthDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AvailableBerthDto>>> FindAvailable([FromBody] BerthAvailabilityRequest request)
    {
        var result = await _berthService.FindAvailableBerthsAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new berth (Admin/Operator only).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BerthDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BerthDto>> Create([FromBody] CreateBerthRequest request)
    {
        var (berth, error) = await _berthService.CreateAsync(request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = berth!.Id }, berth);
    }

    /// <summary>
    /// Updates a berth (Admin/Operator only).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BerthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BerthDto>> Update(Guid id, [FromBody] UpdateBerthRequest request)
    {
        var (berth, error) = await _berthService.UpdateAsync(id, request);
        if (error != null)
        {
            return error == "Berth not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(berth);
    }

    /// <summary>
    /// Updates berth status (Admin/Operator only).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BerthStatus status)
    {
        var (success, error) = await _berthService.UpdateStatusAsync(id, status);
        if (!success)
        {
            return error == "Berth not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes a berth (Admin only).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _berthService.DeleteAsync(id);
        if (!success)
        {
            return error == "Berth not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }
}
