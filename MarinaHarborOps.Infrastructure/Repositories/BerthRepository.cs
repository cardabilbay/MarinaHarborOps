using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for berth (dock space) related database operations.
/// </summary>
public class BerthRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public BerthRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a berth by its ID.
    /// </summary>
    public async Task<Berth?> GetByIdAsync(Guid id)
    {
        return await _context.Berths
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    /// <summary>
    /// Gets a berth by its unique berth number.
    /// </summary>
    public async Task<Berth?> GetByBerthNumberAsync(string berthNumber)
    {
        return await _context.Berths
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.BerthNumber == berthNumber);
    }

    /// <summary>
    /// Gets all berths with pagination.
    /// </summary>
    public async Task<List<Berth>> GetAllAsync(int skip = 0, int take = 50)
    {
        return await _context.Berths
            .AsNoTracking()
            .OrderBy(b => b.BerthNumber)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all berths with a specific status.
    /// </summary>
    public async Task<List<Berth>> GetByStatusAsync(BerthStatus status)
    {
        return await _context.Berths
            .AsNoTracking()
            .Where(b => b.Status == status)
            .OrderBy(b => b.BerthNumber)
            .ToListAsync();
    }

    /// <summary>
    /// Gets available berths that can accommodate a vessel of given dimensions.
    /// </summary>
    public async Task<List<Berth>> GetAvailableForVesselAsync(
        decimal minLength,
        decimal minWidth,
        decimal minDraft,
        BerthType? type = null)
    {
        var query = _context.Berths
            .AsNoTracking()
            .Where(b =>
                b.Status == BerthStatus.Available &&
                b.MaxLengthInMeters >= minLength &&
                b.MaxWidthInMeters >= minWidth &&
                b.MaxDraftInMeters >= minDraft);

        if (type.HasValue)
            query = query.Where(b => b.Type == type);

        return await query
            .OrderBy(b => b.BasePricePerDay)
            .ToListAsync();
    }

    /// <summary>
    /// Gets berths by section.
    /// </summary>
    public async Task<List<Berth>> GetBySectionAsync(string section)
    {
        return await _context.Berths
            .AsNoTracking()
            .Where(b => b.Section == section)
            .OrderBy(b => b.BerthNumber)
            .ToListAsync();
    }

    /// <summary>
    /// Gets berths with specific amenities.
    /// </summary>
    public async Task<List<Berth>> GetByAmenitiesAsync(
        bool? hasElectricity = null,
        bool? hasWater = null,
        bool? hasFuel = null)
    {
        var query = _context.Berths.AsNoTracking();

        if (hasElectricity.HasValue)
            query = query.Where(b => b.HasElectricity == hasElectricity.Value);
        if (hasWater.HasValue)
            query = query.Where(b => b.HasWater == hasWater.Value);
        if (hasFuel.HasValue)
            query = query.Where(b => b.HasFuel == hasFuel.Value);

        return await query
            .OrderBy(b => b.BerthNumber)
            .ToListAsync();
    }

    /// <summary>
    /// Searches berths by berth number or section.
    /// </summary>
    public async Task<List<Berth>> SearchAsync(string searchTerm, int skip = 0, int take = 50)
    {
        var term = searchTerm.ToLower();
        return await _context.Berths
            .AsNoTracking()
            .Where(b =>
                b.BerthNumber.ToLower().Contains(term) ||
                (b.Section != null && b.Section.ToLower().Contains(term)))
            .OrderBy(b => b.BerthNumber)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new berth.
    /// </summary>
    public async Task<Berth> AddAsync(Berth berth)
    {
        berth.CreatedAt = DateTime.UtcNow;
        _context.Berths.Add(berth);
        await _context.SaveChangesAsync();
        return berth;
    }

    /// <summary>
    /// Updates an existing berth.
    /// </summary>
    public async Task<Berth> UpdateAsync(Berth berth)
    {
        berth.UpdatedAt = DateTime.UtcNow;
        _context.Berths.Update(berth);
        await _context.SaveChangesAsync();
        return berth;
    }

    /// <summary>
    /// Deletes a berth by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var berth = await _context.Berths.FindAsync(id);
        if (berth == null)
            return false;

        _context.Berths.Remove(berth);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Checks if a berth number is already in use.
    /// </summary>
    public async Task<bool> BerthNumberExistsAsync(string berthNumber, Guid? excludeId = null)
    {
        var query = _context.Berths.AsNoTracking().Where(b => b.BerthNumber == berthNumber);
        if (excludeId.HasValue)
            query = query.Where(b => b.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    /// <summary>
    /// Gets count of berths by status.
    /// </summary>
    public async Task<Dictionary<BerthStatus, int>> GetCountByStatusAsync()
    {
        return await _context.Berths
            .AsNoTracking()
            .GroupBy(b => b.Status)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
    }
}
