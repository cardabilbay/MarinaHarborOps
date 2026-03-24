using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.TechnicalRequests;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for technical support request operations.
/// Workflow: Owner creates → Operator reviews → Team assigned → Team completes.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.General)]
public class TechnicalRequestsController : BaseApiController
{
    private readonly TechnicalRequestService _technicalRequestService;

    public TechnicalRequestsController(TechnicalRequestService technicalRequestService)
    {
        _technicalRequestService = technicalRequestService;
    }

    /// <summary>
    /// Gets all technical requests (Admin/Operator only).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(TechnicalRequestListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TechnicalRequestListResponse>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _technicalRequestService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets a technical request by ID.
    /// Owners can only see their own requests. Admin/Operator/TechnicalTeam can see all.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalRequestDto>> GetById(Guid id)
    {
        var request = await _technicalRequestService.GetByIdAsync(id);
        if (request == null)
        {
            return NotFound(new { Message = "Technical request not found" });
        }

        // Owners can only see their own requests
        if (!IsAdmin && !IsOperator && !IsTechnicalTeam && request.UserId != CurrentUserId)
        {
            return Forbid();
        }

        return Ok(request);
    }

    /// <summary>
    /// Gets the current user's technical requests.
    /// </summary>
    [HttpGet("my-requests")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(TechnicalRequestListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TechnicalRequestListResponse>> GetMyRequests([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _technicalRequestService.GetByUserAsync(CurrentUserId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets technical requests pending operator review.
    /// </summary>
    [HttpGet("pending-review")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(TechnicalRequestListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TechnicalRequestListResponse>> GetPendingReview([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _technicalRequestService.GetPendingReviewAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets technical requests by status (Admin/Operator only).
    /// </summary>
    [HttpGet("status/{status}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(List<TechnicalRequestListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TechnicalRequestListItemDto>>> GetByStatus(TechnicalRequestStatus status)
    {
        var result = await _technicalRequestService.GetByStatusAsync(status);
        return Ok(result);
    }

    /// <summary>
    /// Gets technical requests assigned to a team (TechnicalTeam/Admin/Operator).
    /// </summary>
    [HttpGet("team/{teamId:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator},{RoleNames.TechnicalTeam}")]
    [ProducesResponseType(typeof(TechnicalRequestListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<TechnicalRequestListResponse>> GetByTeam(Guid teamId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _technicalRequestService.GetByTeamAsync(teamId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new technical request.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TechnicalRequestDto>> Create([FromBody] CreateTechnicalRequestRequest request)
    {
        var (technicalRequest, error) = await _technicalRequestService.CreateAsync(CurrentUserId, request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = technicalRequest!.Id }, technicalRequest);
    }

    /// <summary>
    /// Updates a technical request (Owner only, pending review status).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalRequestDto>> Update(Guid id, [FromBody] UpdateTechnicalRequestRequest request)
    {
        var (technicalRequest, error) = await _technicalRequestService.UpdateAsync(id, CurrentUserId, request);
        if (error != null)
        {
            return error == "Technical request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(technicalRequest);
    }

    /// <summary>
    /// Reviews a technical request - approve or reject (Operator/Admin only).
    /// </summary>
    [HttpPost("{id:guid}/review")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalRequestDto>> Review(Guid id, [FromBody] TechnicalRequestReviewRequest request)
    {
        var (technicalRequest, error) = await _technicalRequestService.ReviewAsync(id, CurrentUserId, request);
        if (error != null)
        {
            return error == "Technical request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(technicalRequest);
    }

    /// <summary>
    /// Assigns a team to a technical request (Operator/Admin only).
    /// </summary>
    [HttpPost("{id:guid}/assign-team")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalRequestDto>> AssignTeam(Guid id, [FromBody] AssignTeamRequest request)
    {
        var (technicalRequest, error) = await _technicalRequestService.AssignTeamAsync(id, CurrentUserId, request);
        if (error != null)
        {
            return error == "Technical request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(technicalRequest);
    }

    /// <summary>
    /// Accepts assignment and starts work (TechnicalTeam only).
    /// </summary>
    [HttpPost("{id:guid}/start-work")]
    [Authorize(Roles = $"{RoleNames.TechnicalTeam},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalRequestDto>> StartWork(Guid id, [FromQuery] Guid teamId)
    {
        var (technicalRequest, error) = await _technicalRequestService.AcceptAndStartWorkAsync(id, teamId);
        if (error != null)
        {
            return error == "Technical request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(technicalRequest);
    }

    /// <summary>
    /// Updates work progress and completes the request (TechnicalTeam only).
    /// </summary>
    [HttpPatch("{id:guid}/progress")]
    [Authorize(Roles = $"{RoleNames.TechnicalTeam},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(TechnicalRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TechnicalRequestDto>> UpdateProgress(Guid id, [FromQuery] Guid teamId, [FromBody] TechnicalRequestTeamUpdateRequest request)
    {
        var (technicalRequest, error) = await _technicalRequestService.UpdateWorkProgressAsync(id, teamId, request);
        if (error != null)
        {
            return error == "Technical request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(technicalRequest);
    }

    /// <summary>
    /// Cancels a technical request.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var (success, error) = await _technicalRequestService.CancelAsync(id, CurrentUserId);
        if (!success)
        {
            return error == "Technical request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }
}
