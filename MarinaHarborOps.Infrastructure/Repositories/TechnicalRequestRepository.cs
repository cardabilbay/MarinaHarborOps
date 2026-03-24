using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for technical support request database operations.
/// </summary>
public class TechnicalRequestRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public TechnicalRequestRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a technical request by its ID with navigation properties.
    /// </summary>
    public async Task<TechnicalRequest?> GetByIdAsync(
        Guid id,
        bool includeUser = false,
        bool includeBoat = false,
        bool includeAssignedTeam = false)
    {
        var query = _context.TechnicalRequests.AsNoTracking();

        if (includeUser)
            query = query.Include(t => t.User);
        if (includeBoat)
            query = query.Include(t => t.Boat);
        if (includeAssignedTeam)
            query = query.Include(t => t.AssignedTeam);

        return await query.FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <summary>
    /// Gets all technical requests for a specific user.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetByUserIdAsync(Guid userId, int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .Include(t => t.Boat)
            .Include(t => t.AssignedTeam)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all technical requests for a specific boat.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetByBoatIdAsync(Guid boatId, int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t => t.BoatId == boatId)
            .Include(t => t.User)
            .Include(t => t.AssignedTeam)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all technical requests assigned to a specific team.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetByAssignedTeamAsync(Guid teamId, int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t => t.AssignedTeamId == teamId)
            .Include(t => t.User)
            .Include(t => t.Boat)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.AssignedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets technical requests by status.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetByStatusAsync(TechnicalRequestStatus status, int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t => t.Status == status)
            .Include(t => t.User)
            .Include(t => t.Boat)
            .Include(t => t.AssignedTeam)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets technical requests that are pending operator review.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetPendingReviewAsync(int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t => t.Status == TechnicalRequestStatus.PendingOperatorReview)
            .Include(t => t.User)
            .Include(t => t.Boat)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets technical requests that are pending team assignment (approved, no team assigned).
    /// </summary>
    public async Task<List<TechnicalRequest>> GetPendingAssignmentAsync(int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t =>
                t.Status == TechnicalRequestStatus.ApprovedByOperator &&
                t.AssignedTeamId == null)
            .Include(t => t.User)
            .Include(t => t.Boat)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.ReviewedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all technical requests with pagination.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetAllAsync(int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Include(t => t.User)
            .Include(t => t.Boat)
            .Include(t => t.AssignedTeam)
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new technical request.
    /// </summary>
    public async Task<TechnicalRequest> AddAsync(TechnicalRequest request)
    {
        request.CreatedAt = DateTime.UtcNow;
        _context.TechnicalRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    /// <summary>
    /// Updates an existing technical request.
    /// </summary>
    public async Task<TechnicalRequest> UpdateAsync(TechnicalRequest request)
    {
        request.UpdatedAt = DateTime.UtcNow;
        _context.TechnicalRequests.Update(request);
        await _context.SaveChangesAsync();
        return request;
    }

    /// <summary>
    /// Deletes a technical request by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var request = await _context.TechnicalRequests.FindAsync(id);
        if (request == null)
            return false;

        _context.TechnicalRequests.Remove(request);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Gets technical requests reviewed by a specific operator.
    /// </summary>
    public async Task<List<TechnicalRequest>> GetByReviewingOperatorAsync(Guid operatorId, int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t => t.ReviewedByOperatorId == operatorId)
            .Include(t => t.User)
            .Include(t => t.Boat)
            .Include(t => t.AssignedTeam)
            .OrderByDescending(t => t.ReviewedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    /// <summary>
    /// Gets count of technical requests by status.
    /// </summary>
    public async Task<Dictionary<TechnicalRequestStatus, int>> GetCountByStatusAsync()
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .GroupBy(t => t.Status)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Gets high priority technical requests (priority >= 4).
    /// </summary>
    public async Task<List<TechnicalRequest>> GetHighPriorityAsync(int skip = 0, int take = 50)
    {
        return await _context.TechnicalRequests
            .AsNoTracking()
            .Where(t =>
                t.Priority >= 4 &&
                t.Status != TechnicalRequestStatus.Completed &&
                t.Status != TechnicalRequestStatus.RejectedByOperator &&
                t.Status != TechnicalRequestStatus.Cancelled)
            .Include(t => t.User)
            .Include(t => t.Boat)
            .Include(t => t.AssignedTeam)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }
}
