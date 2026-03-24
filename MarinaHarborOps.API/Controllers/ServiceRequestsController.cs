using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.ServiceRequests;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for service request operations (water, fuel, waste, cleaning, etc.).
/// Owners can create and manage their requests. Operators can process them.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.General)]
public class ServiceRequestsController : BaseApiController
{
    private readonly ServiceRequestService _serviceRequestService;

    public ServiceRequestsController(ServiceRequestService serviceRequestService)
    {
        _serviceRequestService = serviceRequestService;
    }

    /// <summary>
    /// Gets all service requests (Admin/Operator only).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(ServiceRequestListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceRequestListResponse>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _serviceRequestService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets a service request by ID.
    /// Owners can only see their own requests. Admin/Operator can see all.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceRequestDto>> GetById(Guid id)
    {
        var request = await _serviceRequestService.GetByIdAsync(id);
        if (request == null)
        {
            return NotFound(new { Message = "Service request not found" });
        }

        // Owners can only see their own requests
        if (!IsAdmin && !IsOperator && request.UserId != CurrentUserId)
        {
            return Forbid();
        }

        return Ok(request);
    }

    /// <summary>
    /// Gets the current user's service requests.
    /// </summary>
    [HttpGet("my-requests")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(ServiceRequestListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceRequestListResponse>> GetMyRequests([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _serviceRequestService.GetByUserAsync(CurrentUserId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets service requests by status (Admin/Operator only).
    /// </summary>
    [HttpGet("status/{status}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(List<ServiceRequestListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ServiceRequestListItemDto>>> GetByStatus(ServiceRequestStatus status)
    {
        var result = await _serviceRequestService.GetByStatusAsync(status);
        return Ok(result);
    }

    /// <summary>
    /// Gets service requests for a specific booking.
    /// </summary>
    [HttpGet("booking/{bookingId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(List<ServiceRequestDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ServiceRequestDto>>> GetByBooking(Guid bookingId)
    {
        var result = await _serviceRequestService.GetByBookingAsync(bookingId);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new service request.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceRequestDto>> Create([FromBody] CreateServiceRequestRequest request)
    {
        var (serviceRequest, error) = await _serviceRequestService.CreateAsync(CurrentUserId, request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = serviceRequest!.Id }, serviceRequest);
    }

    /// <summary>
    /// Updates a service request (Owner only, pending status).
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceRequestDto>> Update(Guid id, [FromBody] UpdateServiceRequestRequest request)
    {
        var (serviceRequest, error) = await _serviceRequestService.UpdateAsync(id, CurrentUserId, request);
        if (error != null)
        {
            return error == "Service request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(serviceRequest);
    }

    /// <summary>
    /// Updates service request status (Admin/Operator only).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(ServiceRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceRequestDto>> UpdateStatus(Guid id, [FromBody] ServiceRequestStatusUpdateRequest request)
    {
        var (serviceRequest, error) = await _serviceRequestService.UpdateStatusAsync(id, request);
        if (error != null)
        {
            return error == "Service request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(serviceRequest);
    }

    /// <summary>
    /// Cancels a service request.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var (success, error) = await _serviceRequestService.CancelAsync(id, CurrentUserId);
        if (!success)
        {
            return error == "Service request not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }
}
