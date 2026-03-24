using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for boat-related database operations.
/// </summary>
public class BoatRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public BoatRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a boat by its ID with optional navigation properties.
    /// </summary>
    public async Task<Boat?> GetByIdAsync(Guid id, bool includeOwner = false, bool includeBookings = false)
    {
        var query = _context.Boats.AsNoTracking();

        if (includeOwner)
            query = query.Include(b => b.Owner);
        if (includeBookings)
            query = query.Include(b => b.Bookings);

        return await query.FirstOrDefaultAsync(b => b.Id == id);
    }

    /// <summary>
    /// Gets a boat by registration number (unique identifier).
    /// </summary>
    public async Task<Boat?> GetByRegistrationNumberAsync(string registrationNumber)
    {
        return await _context.Boats
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.RegistrationNumber == registrationNumber);
    }

    /// <summary>
    /// Gets all boats belonging to a specific owner.
    /// </summary>
    public async Task<List<Boat>> GetByOwnerIdAsync(Guid ownerId)
    {
        return await _context.Boats
            .AsNoTracking()
            .Where(b => b.OwnerId == ownerId)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all boats with pagination.
    /// </summary>
    public async Task<List<Boat>> GetAllAsync(int skip = 0, int take = 50)
    {
        return await _context.Boats
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Searches boats by name or registration number.
    /// </summary>
    public async Task<List<Boat>> SearchAsync(string searchTerm, int skip = 0, int take = 50)
    {
        var term = searchTerm.ToLower();
        return await _context.Boats
            .AsNoTracking()
            .Where(b =>
                b.Name.ToLower().Contains(term) ||
                b.RegistrationNumber.ToLower().Contains(term) ||
                (b.Manufacturer != null && b.Manufacturer.ToLower().Contains(term)))
            .OrderBy(b => b.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new boat.
    /// </summary>
    public async Task<Boat> AddAsync(Boat boat)
    {
        boat.CreatedAt = DateTime.UtcNow;
        _context.Boats.Add(boat);
        await _context.SaveChangesAsync();
        return boat;
    }

    /// <summary>
    /// Updates an existing boat.
    /// </summary>
    public async Task<Boat> UpdateAsync(Boat boat)
    {
        boat.UpdatedAt = DateTime.UtcNow;
        _context.Boats.Update(boat);
        await _context.SaveChangesAsync();
        return boat;
    }

    /// <summary>
    /// Deletes a boat by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var boat = await _context.Boats.FindAsync(id);
        if (boat == null)
            return false;

        _context.Boats.Remove(boat);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Checks if a registration number is already in use.
    /// </summary>
    public async Task<bool> RegistrationNumberExistsAsync(string registrationNumber, Guid? excludeId = null)
    {
        var query = _context.Boats.AsNoTracking().Where(b => b.RegistrationNumber == registrationNumber);
        if (excludeId.HasValue)
            query = query.Where(b => b.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    /// <summary>
    /// Gets the count of boats owned by a user.
    /// </summary>
    public async Task<int> GetCountByOwnerAsync(Guid ownerId)
    {
        return await _context.Boats
            .AsNoTracking()
            .CountAsync(b => b.OwnerId == ownerId);
    }
}
