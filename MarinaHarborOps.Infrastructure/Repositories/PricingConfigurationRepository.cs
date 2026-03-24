using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for pricing configuration database operations.
/// </summary>
public class PricingConfigurationRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public PricingConfigurationRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets the currently active pricing configuration.
    /// </summary>
    public async Task<PricingConfiguration?> GetActiveAsync()
    {
        return await _context.PricingConfigurations
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Gets a pricing configuration by its ID.
    /// </summary>
    public async Task<PricingConfiguration?> GetByIdAsync(Guid id)
    {
        return await _context.PricingConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Gets all pricing configurations (for history).
    /// </summary>
    public async Task<List<PricingConfiguration>> GetAllAsync()
    {
        return await _context.PricingConfigurations
            .AsNoTracking()
            .OrderByDescending(p => p.EffectiveFrom)
            .ToListAsync();
    }

    /// <summary>
    /// Gets the pricing configuration that was active at a given date.
    /// </summary>
    public async Task<PricingConfiguration?> GetForDateAsync(DateTime date)
    {
        return await _context.PricingConfigurations
            .AsNoTracking()
            .Where(p =>
                p.IsActive &&
                p.EffectiveFrom <= date &&
                (p.EffectiveTo == null || p.EffectiveTo >= date))
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Adds a new pricing configuration.
    /// </summary>
    public async Task<PricingConfiguration> AddAsync(PricingConfiguration config)
    {
        config.CreatedAt = DateTime.UtcNow;
        _context.PricingConfigurations.Add(config);
        await _context.SaveChangesAsync();
        return config;
    }

    /// <summary>
    /// Updates an existing pricing configuration.
    /// </summary>
    public async Task<PricingConfiguration> UpdateAsync(PricingConfiguration config)
    {
        config.UpdatedAt = DateTime.UtcNow;
        _context.PricingConfigurations.Update(config);
        await _context.SaveChangesAsync();
        return config;
    }

    /// <summary>
    /// Sets a pricing configuration as active and deactivates others.
    /// </summary>
    public async Task SetActiveAsync(Guid id)
    {
        // Deactivate all others
        var others = await _context.PricingConfigurations
            .Where(p => p.Id != id && p.IsActive)
            .ToListAsync();

        foreach (var other in others)
        {
            other.IsActive = false;
            other.UpdatedAt = DateTime.UtcNow;
        }

        // Activate the target
        var target = await _context.PricingConfigurations.FindAsync(id);
        if (target != null)
        {
            target.IsActive = true;
            target.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a pricing configuration by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var config = await _context.PricingConfigurations.FindAsync(id);
        if (config == null)
            return false;

        _context.PricingConfigurations.Remove(config);
        await _context.SaveChangesAsync();
        return true;
    }
}
