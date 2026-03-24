using Microsoft.EntityFrameworkCore;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Data;

namespace MarinaHarborOps.Infrastructure.Repositories;

/// <summary>
/// Repository for technical team database operations.
/// </summary>
public class TechnicalTeamRepository
{
    private readonly MarinaHarborOpsDbContext _context;

    public TechnicalTeamRepository(MarinaHarborOpsDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a technical team by its ID.
    /// </summary>
    public async Task<TechnicalTeam?> GetByIdAsync(Guid id)
    {
        return await _context.TechnicalTeams
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <summary>
    /// Gets all technical teams.
    /// </summary>
    public async Task<List<TechnicalTeam>> GetAllAsync()
    {
        return await _context.TechnicalTeams
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Gets all active technical teams.
    /// </summary>
    public async Task<List<TechnicalTeam>> GetActiveTeamsAsync()
    {
        return await _context.TechnicalTeams
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Gets teams by availability status.
    /// </summary>
    public async Task<List<TechnicalTeam>> GetByAvailabilityAsync(TechnicalTeamAvailability availability)
    {
        return await _context.TechnicalTeams
            .AsNoTracking()
            .Where(t => t.IsActive && t.Availability == availability)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Gets available teams (active and not busy).
    /// </summary>
    public async Task<List<TechnicalTeam>> GetAvailableTeamsAsync()
    {
        return await _context.TechnicalTeams
            .AsNoTracking()
            .Where(t =>
                t.IsActive &&
                t.Availability == TechnicalTeamAvailability.Available)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Searches teams by name or specializations.
    /// </summary>
    public async Task<List<TechnicalTeam>> SearchAsync(string searchTerm)
    {
        var term = searchTerm.ToLower();
        return await _context.TechnicalTeams
            .AsNoTracking()
            .Where(t =>
                t.Name.ToLower().Contains(term) ||
                (t.Specializations != null && t.Specializations.ToLower().Contains(term)) ||
                (t.Description != null && t.Description.ToLower().Contains(term)))
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new technical team.
    /// </summary>
    public async Task<TechnicalTeam> AddAsync(TechnicalTeam team)
    {
        team.CreatedAt = DateTime.UtcNow;
        _context.TechnicalTeams.Add(team);
        await _context.SaveChangesAsync();
        return team;
    }

    /// <summary>
    /// Updates an existing technical team.
    /// </summary>
    public async Task<TechnicalTeam> UpdateAsync(TechnicalTeam team)
    {
        team.UpdatedAt = DateTime.UtcNow;
        _context.TechnicalTeams.Update(team);
        await _context.SaveChangesAsync();
        return team;
    }

    /// <summary>
    /// Deletes a technical team by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var team = await _context.TechnicalTeams.FindAsync(id);
        if (team == null)
            return false;

        _context.TechnicalTeams.Remove(team);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Checks if a team name is already in use.
    /// </summary>
    public async Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
    {
        var query = _context.TechnicalTeams.AsNoTracking().Where(t => t.Name == name);
        if (excludeId.HasValue)
            query = query.Where(t => t.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    /// <summary>
    /// Gets teams with their current workload (count of active requests).
    /// </summary>
    public async Task<List<(TechnicalTeam Team, int ActiveRequestCount)>> GetTeamsWithWorkloadAsync()
    {
        var teams = await _context.TechnicalTeams
            .AsNoTracking()
            .Where(t => t.IsActive)
            .ToListAsync();

        var result = new List<(TechnicalTeam Team, int ActiveRequestCount)>();
        foreach (var team in teams)
        {
            var count = await _context.TechnicalRequests
                .AsNoTracking()
                .CountAsync(r =>
                    r.AssignedTeamId == team.Id &&
                    r.Status != TechnicalRequestStatus.Completed &&
                    r.Status != TechnicalRequestStatus.Cancelled);
            result.Add((team, count));
        }

        return result;
    }
}
