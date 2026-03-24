using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for booking-related database operations.
/// </summary>
public class BookingRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public BookingRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a booking by its ID with navigation properties.
    /// </summary>
    public async Task<Booking?> GetByIdAsync(
        Guid id,
        bool includeUser = false,
        bool includeBoat = false,
        bool includeBerth = false)
    {
        var query = _context.Bookings.AsNoTracking();

        if (includeUser)
            query = query.Include(b => b.User);
        if (includeBoat)
            query = query.Include(b => b.Boat);
        if (includeBerth)
            query = query.Include(b => b.Berth);

        return await query.FirstOrDefaultAsync(b => b.Id == id);
    }

    /// <summary>
    /// Gets all bookings for a specific user.
    /// </summary>
    public async Task<List<Booking>> GetByUserIdAsync(Guid userId, int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .Include(b => b.Boat)
            .Include(b => b.Berth)
            .OrderByDescending(b => b.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all bookings for a specific boat.
    /// </summary>
    public async Task<List<Booking>> GetByBoatIdAsync(Guid boatId, int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.BoatId == boatId)
            .Include(b => b.User)
            .Include(b => b.Berth)
            .OrderByDescending(b => b.StartDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all bookings for a specific berth.
    /// </summary>
    public async Task<List<Booking>> GetByBerthIdAsync(Guid berthId, int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.BerthId == berthId)
            .Include(b => b.User)
            .Include(b => b.Boat)
            .OrderByDescending(b => b.StartDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets bookings by status with pagination.
    /// </summary>
    public async Task<List<Booking>> GetByStatusAsync(BookingStatus status, int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.Status == status)
            .Include(b => b.User)
            .Include(b => b.Boat)
            .Include(b => b.Berth)
            .OrderByDescending(b => b.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets bookings that need operator approval (Pending status).
    /// </summary>
    public async Task<List<Booking>> GetPendingApprovalAsync(int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.Status == BookingStatus.Pending)
            .Include(b => b.User)
            .Include(b => b.Boat)
            .Include(b => b.Berth)
            .OrderBy(b => b.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all bookings with pagination.
    /// </summary>
    public async Task<List<Booking>> GetAllAsync(int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Boat)
            .Include(b => b.Berth)
            .OrderByDescending(b => b.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets bookings that overlap with a given date range for a specific berth.
    /// Useful for availability checking.
    /// </summary>
    public async Task<List<Booking>> GetOverlappingBookingsAsync(
        Guid berthId,
        DateTime startDate,
        DateTime endDate,
        Guid? excludeBookingId = null)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.BerthId == berthId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Rejected &&
                b.StartDate < endDate &&
                b.EndDate > startDate);

        if (excludeBookingId.HasValue)
            query = query.Where(b => b.Id != excludeBookingId.Value);

        return await query.ToListAsync();
    }

    /// <summary>
    /// Gets active bookings (not cancelled or rejected) for a berth within a date range.
    /// </summary>
    public async Task<List<Booking>> GetActiveBookingsForPeriodAsync(
        Guid berthId,
        DateTime startDate,
        DateTime endDate)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.BerthId == berthId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Rejected &&
                b.StartDate < endDate &&
                b.EndDate > startDate)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new booking.
    /// </summary>
    public async Task<Booking> AddAsync(Booking booking)
    {
        booking.CreatedAt = DateTime.UtcNow;
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    /// <summary>
    /// Updates an existing booking.
    /// </summary>
    public async Task<Booking> UpdateAsync(Booking booking)
    {
        booking.UpdatedAt = DateTime.UtcNow;
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    /// <summary>
    /// Deletes a booking by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return false;

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets bookings approved by a specific operator.
    /// </summary>
    public async Task<List<Booking>> GetByApprovingOperatorAsync(Guid operatorId, int skip = 0, int take = 50)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.ApprovedByOperatorId == operatorId)
            .Include(b => b.User)
            .Include(b => b.Boat)
            .Include(b => b.Berth)
            .OrderByDescending(b => b.ApprovedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets count of bookings by status.
    /// </summary>
    public async Task<Dictionary<BookingStatus, int>> GetCountByStatusAsync()
    {
        return await _context.Bookings
            .AsNoTracking()
            .GroupBy(b => b.Status)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
    }
}
