using MarinaHarborOps.API.Extensions;
using MarinaHarborOps.Core.DTOs.Pricing;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MarinaHarborOps.API.Controllers;

/// <summary>
/// Controller for pricing configuration management.
/// Admin only - manages pricing rules and discounts.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.RateLimitPolicies.Relaxed)]
public class PricingController : BaseApiController
{
    private readonly PricingConfigurationService _pricingService;

    public PricingController(PricingConfigurationService pricingService)
    {
        _pricingService = pricingService;
    }

    /// <summary>
    /// Gets all pricing configurations.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(PricingConfigurationListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PricingConfigurationListResponse>> GetAll()
    {
        var result = await _pricingService.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Gets the currently active pricing configuration.
    /// </summary>
    [HttpGet("active")]
    [Authorize]
    [ProducesResponseType(typeof(PricingConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingConfigurationDto>> GetActive()
    {
        var config = await _pricingService.GetActiveAsync();
        if (config == null)
        {
            return NotFound(new { Message = "No active pricing configuration found" });
        }

        return Ok(config);
    }

    /// <summary>
    /// Gets a pricing configuration by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Operator}")]
    [ProducesResponseType(typeof(PricingConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PricingConfigurationDto>> GetById(Guid id)
    {
        var config = await _pricingService.GetByIdAsync(id);
        if (config == null)
        {
            return NotFound(new { Message = "Pricing configuration not found" });
        }

        return Ok(config);
    }

    /// <summary>
    /// Creates a new pricing configuration (Admin only).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(typeof(PricingConfigurationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PricingConfigurationDto>> Create([FromBody] CreatePricingConfigurationRequest request)
    {
        var (config, error) = await _pricingService.CreateAsync(request);
        if (error != null)
        {
            return BadRequest(new { Message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = config!.Id }, config);
    }

    /// <summary>
    /// Activates a pricing configuration (Admin only).
    /// Deactivates the current active configuration.
    /// </summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(Guid id)
    {
        var (success, error) = await _pricingService.ActivateAsync(id);
        if (!success)
        {
            return error == "Pricing configuration not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Deactivates the current active pricing configuration (Admin only).
    /// </summary>
    [HttpPost("deactivate-current")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateCurrent()
    {
        var (success, error) = await _pricingService.DeactivateCurrentAsync();
        if (!success)
        {
            return NotFound(new { Message = error });
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes a pricing configuration (Admin only).
    /// Cannot delete active configuration.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _pricingService.DeleteAsync(id);
        if (!success)
        {
            return error == "Pricing configuration not found"
                ? NotFound(new { Message = error })
                : BadRequest(new { Message = error });
        }

        return NoContent();
    }
}
