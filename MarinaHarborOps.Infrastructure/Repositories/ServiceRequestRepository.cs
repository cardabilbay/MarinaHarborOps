using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for service request (water, waste, fuel, etc.) database operations.
/// </summary>
public class ServiceRequestRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public ServiceRequestRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a service request by its ID.
    /// </summary>
    public async Task<ServiceRequest?> GetByIdAsync(Guid id, bool includeUser = false, bool includeBoat = false)
    {
        var query = _context.ServiceRequests.AsNoTracking();

        if (includeUser)
            query = query.Include(s => s.User);
        if (includeBoat)
            query = query.Include(s => s.Boat);

        return await query.FirstOrDefaultAsync(s => s.Id == id);
    }

    /// <summary>
    /// Gets all service requests for a specific user.
    /// </summary>
    public async Task<List<ServiceRequest>> GetByUserIdAsync(Guid userId, int skip = 0, int take = 50)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .Include(s => s.Boat)
            .OrderByDescending(s => s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all service requests for a specific boat.
    /// </summary>
    public async Task<List<ServiceRequest>> GetByBoatIdAsync(Guid boatId, int skip = 0, int take = 50)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s => s.BoatId == boatId)
            .OrderByDescending(s => s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets service requests for a specific booking.
    /// </summary>
    public async Task<List<ServiceRequest>> GetByBookingIdAsync(Guid bookingId)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s => s.BookingId == bookingId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Gets service requests by status.
    /// </summary>
    public async Task<List<ServiceRequest>> GetByStatusAsync(ServiceRequestStatus status, int skip = 0, int take = 50)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s => s.Status == status)
            .Include(s => s.User)
            .Include(s => s.Boat)
            .OrderByDescending(s => s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets service requests by service type.
    /// </summary>
    public async Task<List<ServiceRequest>> GetByServiceTypeAsync(ServiceType serviceType, int skip = 0, int take = 50)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s => s.ServiceType == serviceType)
            .Include(s => s.User)
            .Include(s => s.Boat)
            .OrderByDescending(s => s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all service requests with pagination.
    /// </summary>
    public async Task<List<ServiceRequest>> GetAllAsync(int skip = 0, int take = 50)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Include(s => s.User)
            .Include(s => s.Boat)
            .OrderByDescending(s => s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets pending service requests (not yet started or completed).
    /// </summary>
    public async Task<List<ServiceRequest>> GetPendingAsync(int skip = 0, int take = 50)
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s => s.Status == ServiceRequestStatus.Pending || s.Status == ServiceRequestStatus.InProgress)
            .Include(s => s.User)
            .Include(s => s.Boat)
            .OrderBy(s => s.RequestedDateTime ?? s.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new service request.
    /// </summary>
    public async Task<ServiceRequest> AddAsync(ServiceRequest request)
    {
        request.CreatedAt = DateTime.UtcNow;
        _context.ServiceRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    /// <summary>
    /// Updates an existing service request.
    /// </summary>
    public async Task<ServiceRequest> UpdateAsync(ServiceRequest request)
    {
        request.UpdatedAt = DateTime.UtcNow;
        _context.ServiceRequests.Update(request);
        await _context.SaveChangesAsync();
        return request;
    }

    /// <summary>
    /// Deletes a service request by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request == null)
            return false;

        _context.ServiceRequests.Remove(request);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets count of service requests by status.
    /// </summary>
    public async Task<Dictionary<ServiceRequestStatus, int>> GetCountByStatusAsync()
    {
        return await _context.ServiceRequests
            .AsNoTracking()
            .GroupBy(s => s.Status)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Gets service requests that need to be scheduled (pending with requested date).
    /// </summary>
    public async Task<List<ServiceRequest>> GetScheduledForDateAsync(DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        return await _context.ServiceRequests
            .AsNoTracking()
            .Where(s =>
                s.Status == ServiceRequestStatus.Pending &&
                s.RequestedDateTime.HasValue &&
                s.RequestedDateTime >= startOfDay &&
                s.RequestedDateTime < endOfDay)
            .Include(s => s.User)
            .Include(s => s.Boat)
            .OrderBy(s => s.RequestedDateTime)
            .ToListAsync();
    }
}
