using MarinaHarborOps.Core.DTOs.TechnicalTeams;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for technical team management.
/// </summary>
public class TechnicalTeamService
{
    private readonly TechnicalTeamRepository _teamRepository;
    private readonly TechnicalRequestRepository _requestRepository;

    public TechnicalTeamService(
        TechnicalTeamRepository teamRepository,
        TechnicalRequestRepository requestRepository)
    {
        _teamRepository = teamRepository;
        _requestRepository = requestRepository;
    }

    /// <summary>
    /// Gets a technical team by ID.
    /// </summary>
    public async Task<TechnicalTeamDto?> GetByIdAsync(Guid id)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null) return null;

        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();
        var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == id);
        return EntityMappers.ToTechnicalTeamDto(team, teamWorkload.ActiveRequestCount);
    }

    /// <summary>
    /// Gets all technical teams.
    /// </summary>
    public async Task<TechnicalTeamListResponse> GetAllAsync()
    {
        var teams = await _teamRepository.GetAllAsync();
        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();

        var items = teams.Select(team =>
        {
            var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == team.Id);
            return EntityMappers.ToTechnicalTeamListItemDto(team, teamWorkload.ActiveRequestCount);
        }).ToList();

        return new TechnicalTeamListResponse
        {
            Items = items,
            TotalCount = items.Count
        };
    }

    /// <summary>
    /// Gets available teams (for assignment).
    /// </summary>
    public async Task<List<TechnicalTeamListItemDto>> GetAvailableTeamsAsync()
    {
        var teams = await _teamRepository.GetAvailableTeamsAsync();
        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();

        return teams.Select(team =>
        {
            var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == team.Id);
            return EntityMappers.ToTechnicalTeamListItemDto(team, teamWorkload.ActiveRequestCount);
        }).ToList();
    }

    /// <summary>
    /// Gets teams by availability status.
    /// </summary>
    public async Task<List<TechnicalTeamListItemDto>> GetByAvailabilityAsync(TechnicalTeamAvailability availability)
    {
        var teams = await _teamRepository.GetByAvailabilityAsync(availability);
        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();

        return teams.Select(team =>
        {
            var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == team.Id);
            return EntityMappers.ToTechnicalTeamListItemDto(team, teamWorkload.ActiveRequestCount);
        }).ToList();
    }

    /// <summary>
    /// Creates a new technical team.
    /// </summary>
    public async Task<(TechnicalTeamDto? Team, string? Error)> CreateAsync(CreateTechnicalTeamRequest request)
    {
        // Check if team name already exists
        if (await _teamRepository.NameExistsAsync(request.Name))
        {
            return (null, "A team with this name already exists");
        }

        var team = EntityMappers.ToTechnicalTeam(request);
        var createdTeam = await _teamRepository.AddAsync(team);

        return (EntityMappers.ToTechnicalTeamDto(createdTeam, 0), null);
    }

    /// <summary>
    /// Updates an existing technical team.
    /// </summary>
    public async Task<(TechnicalTeamDto? Team, string? Error)> UpdateAsync(Guid id, UpdateTechnicalTeamRequest request)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null)
        {
            return (null, "Team not found");
        }

        // Check if new name conflicts with another team
        if (team.Name != request.Name && await _teamRepository.NameExistsAsync(request.Name, id))
        {
            return (null, "A team with this name already exists");
        }

        EntityMappers.UpdateTechnicalTeam(team, request);
        await _teamRepository.UpdateAsync(team);

        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();
        var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == id);
        return (EntityMappers.ToTechnicalTeamDto(team, teamWorkload.ActiveRequestCount), null);
    }

    /// <summary>
    /// Updates team availability status.
    /// </summary>
    public async Task<(bool Success, string? Error)> UpdateAvailabilityAsync(Guid id, TechnicalTeamAvailability availability)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null)
        {
            return (false, "Team not found");
        }

        // Check if team has active requests when trying to set to unavailable
        if (availability == TechnicalTeamAvailability.Unavailable)
        {
            var workload = await _teamRepository.GetTeamsWithWorkloadAsync();
            var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == id);
            if (teamWorkload.ActiveRequestCount > 0)
            {
                return (false, "Cannot set team to unavailable while they have active requests");
            }
        }

        team.Availability = availability;
        await _teamRepository.UpdateAsync(team);

        return (true, null);
    }

    /// <summary>
    /// Deactivates a technical team.
    /// </summary>
    public async Task<(bool Success, string? Error)> DeactivateAsync(Guid id)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null)
        {
            return (false, "Team not found");
        }

        // Check if team has active requests
        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();
        var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == id);
        if (teamWorkload.ActiveRequestCount > 0)
        {
            return (false, "Cannot deactivate team while they have active requests");
        }

        team.IsActive = false;
        team.Availability = TechnicalTeamAvailability.Unavailable;
        await _teamRepository.UpdateAsync(team);

        return (true, null);
    }

    /// <summary>
    /// Activates a technical team.
    /// </summary>
    public async Task<(bool Success, string? Error)> ActivateAsync(Guid id)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null)
        {
            return (false, "Team not found");
        }

        team.IsActive = true;
        team.Availability = TechnicalTeamAvailability.Available;
        await _teamRepository.UpdateAsync(team);

        return (true, null);
    }

    /// <summary>
    /// Deletes a technical team (only if inactive and no requests).
    /// </summary>
    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null)
        {
            return (false, "Team not found");
        }

        if (team.IsActive)
        {
            return (false, "Cannot delete an active team. Deactivate it first.");
        }

        var workload = await _teamRepository.GetTeamsWithWorkloadAsync();
        var teamWorkload = workload.FirstOrDefault(w => w.Team.Id == id);
        if (teamWorkload.ActiveRequestCount > 0)
        {
            return (false, "Cannot delete team with active requests");
        }

        var result = await _teamRepository.DeleteAsync(id);
        return (result, result ? null : "Failed to delete team");
    }
}
