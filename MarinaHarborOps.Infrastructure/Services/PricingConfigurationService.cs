using MarinaHarborOps.Core.DTOs.Pricing;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for managing pricing configurations.
/// </summary>
public class PricingConfigurationService
{
    private readonly PricingConfigurationRepository _pricingRepository;

    public PricingConfigurationService(PricingConfigurationRepository pricingRepository)
    {
        _pricingRepository = pricingRepository;
    }

    /// <summary>
    /// Gets a pricing configuration by ID.
    /// </summary>
    public async Task<PricingConfigurationDto?> GetByIdAsync(Guid id)
    {
        var config = await _pricingRepository.GetByIdAsync(id);
        return config == null ? null : EntityMappers.ToPricingConfigurationDto(config);
    }

    /// <summary>
    /// Gets the currently active pricing configuration.
    /// </summary>
    public async Task<PricingConfigurationDto?> GetActiveAsync()
    {
        var config = await _pricingRepository.GetActiveAsync();
        return config == null ? null : EntityMappers.ToPricingConfigurationDto(config);
    }

    /// <summary>
    /// Gets all pricing configurations.
    /// </summary>
    public async Task<PricingConfigurationListResponse> GetAllAsync()
    {
        var configs = await _pricingRepository.GetAllAsync();

        return new PricingConfigurationListResponse
        {
            Items = configs.Select(EntityMappers.ToPricingConfigurationListItemDto).ToList(),
            TotalCount = configs.Count
        };
    }

    /// <summary>
    /// Creates a new pricing configuration.
    /// If it's the first configuration, it becomes active automatically.
    /// Otherwise, it needs to be activated explicitly.
    /// </summary>
    public async Task<(PricingConfigurationDto? Config, string? Error)> CreateAsync(CreatePricingConfigurationRequest request)
    {
        // Validate discount percentages
        if (request.SixMonthDiscountPercentage < 0 || request.SixMonthDiscountPercentage > 100)
        {
            return (null, "Six month discount percentage must be between 0 and 100");
        }

        if (request.TwelveMonthDiscountPercentage < 0 || request.TwelveMonthDiscountPercentage > 100)
        {
            return (null, "Twelve month discount percentage must be between 0 and 100");
        }

        // Twelve month discount should be greater than or equal to six month discount
        if (request.TwelveMonthDiscountPercentage < request.SixMonthDiscountPercentage)
        {
            return (null, "Twelve month discount should be greater than or equal to six month discount");
        }

        var config = EntityMappers.ToPricingConfiguration(request);

        // Check if this is the first configuration
        var existingConfigs = await _pricingRepository.GetAllAsync();
        if (!existingConfigs.Any())
        {
            config.IsActive = true;
        }
        else
        {
            config.IsActive = false;
        }

        var createdConfig = await _pricingRepository.AddAsync(config);
        return (EntityMappers.ToPricingConfigurationDto(createdConfig), null);
    }

    /// <summary>
    /// Activates a pricing configuration (deactivates the current active one).
    /// </summary>
    public async Task<(bool Success, string? Error)> ActivateAsync(Guid id)
    {
        var config = await _pricingRepository.GetByIdAsync(id);
        if (config == null)
        {
            return (false, "Pricing configuration not found");
        }

        if (config.IsActive)
        {
            return (false, "Pricing configuration is already active");
        }

        // Deactivate current active configuration
        var currentActive = await _pricingRepository.GetActiveAsync();
        if (currentActive != null)
        {
            currentActive.IsActive = false;
            currentActive.EffectiveTo = DateTime.UtcNow;
            await _pricingRepository.UpdateAsync(currentActive);
        }

        // Activate the new configuration
        config.IsActive = true;
        config.EffectiveFrom = DateTime.UtcNow;
        config.EffectiveTo = null;
        await _pricingRepository.UpdateAsync(config);

        return (true, null);
    }

    /// <summary>
    /// Deactivates the current active pricing configuration.
    /// Note: There should always be an active configuration, so this is mainly for admin purposes.
    /// </summary>
    public async Task<(bool Success, string? Error)> DeactivateCurrentAsync()
    {
        var currentActive = await _pricingRepository.GetActiveAsync();
        if (currentActive == null)
        {
            return (false, "No active pricing configuration found");
        }

        currentActive.IsActive = false;
        currentActive.EffectiveTo = DateTime.UtcNow;
        await _pricingRepository.UpdateAsync(currentActive);

        return (true, null);
    }

    /// <summary>
    /// Deletes a pricing configuration (only if not active).
    /// </summary>
    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        var config = await _pricingRepository.GetByIdAsync(id);
        if (config == null)
        {
            return (false, "Pricing configuration not found");
        }

        if (config.IsActive)
        {
            return (false, "Cannot delete an active pricing configuration");
        }

        var result = await _pricingRepository.DeleteAsync(id);
        return (result, result ? null : "Failed to delete pricing configuration");
    }
}
