using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.Bookings;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for booking management operations.
/// Owners can create and manage their bookings. Operators can approve/reject.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.General)]
public class BookingsController : BaseApiController
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Gets all bookings (Admin/Operator only).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BookingListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingListResponse>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _bookingService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets a booking by ID.
    /// Owners can only see their own bookings. Admin/Operator can see all.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingDto>> GetById(Guid id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null)
        {
            return NotFound(new { Message = "Booking not found" });
        }

        // Owners can only see their own bookings
        if (!IsAdmin && !IsOperator && booking.UserId != CurrentUserId)
        {
            return Forbid();
        }

        return Ok(booking);
    }

    /// <summary>
    /// Gets the current user's bookings.
    /// </summary>
    [HttpGet("my-bookings")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(BookingListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingListResponse>> GetMyBookings([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _bookingService.GetByUserAsync(CurrentUserId, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Gets bookings pending operator approval.
    /// </summary>
    [HttpGet("pending-approval")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BookingListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingListResponse>> GetPendingApproval([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _bookingService.GetPendingApprovalAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Calculates price for a potential booking.
    /// </summary>
    [HttpPost("calculate-price")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BookingPriceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookingPriceResponse>> CalculatePrice([FromBody] BookingPriceRequest request)
    {
        var (response, error) = await _bookingService.CalculatePriceAsync(request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return Ok(response);
    }

    /// <summary>
    /// Creates a new booking request.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookingDto>> Create([FromBody] CreateBookingRequest request)
    {
        var (booking, error) = await _bookingService.CreateAsync(CurrentUserId, request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = booking!.Id }, booking);
    }

    /// <summary>
    /// Approves or rejects a booking (Operator/Admin only).
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingDto>> ApproveOrReject(Guid id, [FromBody] BookingApprovalRequest request)
    {
        var (booking, error) = await _bookingService.ApproveOrRejectAsync(id, CurrentUserId, request);
        if (error != null)
        {
            return error == "Booking not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return Ok(booking);
    }

    /// <summary>
    /// Cancels a booking.
    /// Owners can cancel their own pending or approved bookings.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = $"{RoleNames.Owner},{RoleNames.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var (success, error) = await _bookingService.CancelAsync(id, CurrentUserId);
        if (!success)
        {
            return error == "Booking not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }
}
