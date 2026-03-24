using MarinaHarborOps.Core.DTOs.TechnicalRequests;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for handling technical support requests.
/// Includes workflow: Owner creates → Operator reviews → Team assigned → Team completes.
/// </summary>
public class TechnicalRequestService
{
    private readonly TechnicalRequestRepository _technicalRequestRepository;
    private readonly TechnicalTeamRepository _teamRepository;
    private readonly BoatRepository _boatRepository;
    private readonly BookingRepository _bookingRepository;
    private readonly PricingConfigurationRepository _pricingRepository;

    public TechnicalRequestService(
        TechnicalRequestRepository technicalRequestRepository,
        TechnicalTeamRepository teamRepository,
        BoatRepository boatRepository,
        BookingRepository bookingRepository,
        PricingConfigurationRepository pricingRepository)
    {
        _technicalRequestRepository = technicalRequestRepository;
        _teamRepository = teamRepository;
        _boatRepository = boatRepository;
        _bookingRepository = bookingRepository;
        _pricingRepository = pricingRepository;
    }

    /// <summary>
    /// Gets a technical request by ID.
    /// </summary>
    public async Task<TechnicalRequestDto?> GetByIdAsync(Guid id)
    {
        var request = await _technicalRequestRepository.GetByIdAsync(
            id, 
            includeUser: true, 
            includeBoat: true, 
            includeAssignedTeam: true);
        return request == null ? null : EntityMappers.ToTechnicalRequestDto(request);
    }

    /// <summary>
    /// Gets all technical requests with pagination.
    /// </summary>
    public async Task<TechnicalRequestListResponse> GetAllAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var requests = await _technicalRequestRepository.GetAllAsync(skip, pageSize);
        var totalCount = requests.Count;

        return new TechnicalRequestListResponse
        {
            Items = requests.Select(EntityMappers.ToTechnicalRequestListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets technical requests for a specific user (owner).
    /// </summary>
    public async Task<TechnicalRequestListResponse> GetByUserAsync(Guid userId, int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var requests = await _technicalRequestRepository.GetByUserIdAsync(userId, skip, pageSize);
        var totalCount = requests.Count;

        return new TechnicalRequestListResponse
        {
            Items = requests.Select(EntityMappers.ToTechnicalRequestListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets technical requests by status.
    /// </summary>
    public async Task<List<TechnicalRequestListItemDto>> GetByStatusAsync(TechnicalRequestStatus status)
    {
        var requests = await _technicalRequestRepository.GetByStatusAsync(status);
        return requests.Select(EntityMappers.ToTechnicalRequestListItemDto).ToList();
    }

    /// <summary>
    /// Gets technical requests pending operator review.
    /// </summary>
    public async Task<TechnicalRequestListResponse> GetPendingReviewAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var requests = await _technicalRequestRepository.GetByStatusAsync(TechnicalRequestStatus.PendingOperatorReview, skip, pageSize);
        var totalCount = requests.Count;

        return new TechnicalRequestListResponse
        {
            Items = requests.Select(EntityMappers.ToTechnicalRequestListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets technical requests assigned to a specific team.
    /// </summary>
    public async Task<TechnicalRequestListResponse> GetByTeamAsync(Guid teamId, int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var requests = await _technicalRequestRepository.GetByAssignedTeamAsync(teamId, skip, pageSize);
        var totalCount = requests.Count;

        return new TechnicalRequestListResponse
        {
            Items = requests.Select(EntityMappers.ToTechnicalRequestListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Creates a new technical request (by boat owner).
    /// </summary>
    public async Task<(TechnicalRequestDto? Request, string? Error)> CreateAsync(Guid userId, CreateTechnicalRequestRequest request)
    {
        // Validate boat exists and belongs to user
        var boat = await _boatRepository.GetByIdAsync(request.BoatId);
        if (boat == null)
        {
            return (null, "Boat not found");
        }

        if (boat.OwnerId != userId)
        {
            return (null, "You can only request technical support for your own boats");
        }

        // Validate booking if provided
        if (request.BookingId.HasValue)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.BookingId.Value);
            if (booking == null)
            {
                return (null, "Booking not found");
            }

            if (booking.UserId != userId)
            {
                return (null, "You can only request technical support for your own bookings");
            }
        }

        var technicalRequest = EntityMappers.ToTechnicalRequest(request, userId);

        var createdRequest = await _technicalRequestRepository.AddAsync(technicalRequest);

        var result = await _technicalRequestRepository.GetByIdAsync(
            createdRequest.Id, 
            includeUser: true, 
            includeBoat: true);
        return (result == null ? null : EntityMappers.ToTechnicalRequestDto(result), null);
    }

    /// <summary>
    /// Updates a technical request (by owner, only if pending review).
    /// </summary>
    public async Task<(TechnicalRequestDto? Request, string? Error)> UpdateAsync(Guid id, Guid userId, UpdateTechnicalRequestRequest request)
    {
        var technicalRequest = await _technicalRequestRepository.GetByIdAsync(id);
        if (technicalRequest == null)
        {
            return (null, "Technical request not found");
        }

        if (technicalRequest.UserId != userId)
        {
            return (null, "You can only update your own technical requests");
        }

        if (technicalRequest.Status != TechnicalRequestStatus.PendingOperatorReview)
        {
            return (null, "Can only update technical requests pending review");
        }

        // Update fields
        if (!string.IsNullOrEmpty(request.Title))
            technicalRequest.Title = request.Title;
        if (!string.IsNullOrEmpty(request.Description))
            technicalRequest.Description = request.Description;
        if (request.Priority > 0)
            technicalRequest.Priority = request.Priority;
        technicalRequest.RequestedDateTime = request.RequestedDateTime;
        technicalRequest.Notes = request.Notes;

        await _technicalRequestRepository.UpdateAsync(technicalRequest);

        var result = await _technicalRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        return (result == null ? null : EntityMappers.ToTechnicalRequestDto(result), null);
    }

    /// <summary>
    /// Reviews a technical request (operator action - approve/reject).
    /// </summary>
    public async Task<(TechnicalRequestDto? Request, string? Error)> ReviewAsync(
        Guid id,
        Guid operatorId,
        TechnicalRequestReviewRequest request)
    {
        var technicalRequest = await _technicalRequestRepository.GetByIdAsync(
            id, includeUser: true, includeBoat: true);
        if (technicalRequest == null)
        {
            return (null, "Technical request not found");
        }

        if (technicalRequest.Status != TechnicalRequestStatus.PendingOperatorReview)
        {
            return (null, "Only pending technical requests can be reviewed");
        }

        if (request.IsApproved)
        {
            technicalRequest.Status = TechnicalRequestStatus.ApprovedByOperator;
            technicalRequest.ReviewedByOperatorId = operatorId;
            technicalRequest.ReviewedAt = DateTime.UtcNow;
            technicalRequest.EstimatedCost = request.EstimatedCost;
            technicalRequest.EstimatedHours = request.EstimatedHours;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.RejectionReason))
            {
                return (null, "Rejection reason is required when rejecting a technical request");
            }

            technicalRequest.Status = TechnicalRequestStatus.RejectedByOperator;
            technicalRequest.ReviewedByOperatorId = operatorId;
            technicalRequest.ReviewedAt = DateTime.UtcNow;
            technicalRequest.OperatorRejectionReason = request.RejectionReason;
        }

        await _technicalRequestRepository.UpdateAsync(technicalRequest);

        var result = await _technicalRequestRepository.GetByIdAsync(
            id, includeUser: true, includeBoat: true);
        return (result == null ? null : EntityMappers.ToTechnicalRequestDto(result), null);
    }

    /// <summary>
    /// Assigns a team to a technical request (operator action).
    /// </summary>
    public async Task<(TechnicalRequestDto? Request, string? Error)> AssignTeamAsync(
        Guid id,
        Guid operatorId,
        AssignTeamRequest request)
    {
        var technicalRequest = await _technicalRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        if (technicalRequest == null)
        {
            return (null, "Technical request not found");
        }

        if (technicalRequest.Status != TechnicalRequestStatus.ApprovedByOperator)
        {
            return (null, "Technical request must be approved by operator first");
        }

        // Validate team exists and is available
        var team = await _teamRepository.GetByIdAsync(request.TeamId);
        if (team == null)
        {
            return (null, "Team not found");
        }

        if (!team.IsActive)
        {
            return (null, "Team is not active");
        }

        if (team.Availability == TechnicalTeamAvailability.Unavailable)
        {
            return (null, "Team is currently unavailable");
        }

        technicalRequest.AssignedTeamId = request.TeamId;
        technicalRequest.AssignedByOperatorId = operatorId;
        technicalRequest.AssignedAt = DateTime.UtcNow;
        technicalRequest.Status = TechnicalRequestStatus.AssignedToTeam;

        await _technicalRequestRepository.UpdateAsync(technicalRequest);

        var result = await _technicalRequestRepository.GetByIdAsync(
            id, includeUser: true, includeBoat: true, includeAssignedTeam: true);
        return (result == null ? null : EntityMappers.ToTechnicalRequestDto(result), null);
    }

    /// <summary>
    /// Accepts a technical request assignment (team action - starts work).
    /// </summary>
    public async Task<(TechnicalRequestDto? Request, string? Error)> AcceptAndStartWorkAsync(Guid id, Guid teamId)
    {
        var technicalRequest = await _technicalRequestRepository.GetByIdAsync(id);
        if (technicalRequest == null)
        {
            return (null, "Technical request not found");
        }

        if (technicalRequest.AssignedTeamId != teamId)
        {
            return (null, "This request is not assigned to your team");
        }

        if (technicalRequest.Status != TechnicalRequestStatus.AssignedToTeam)
        {
            return (null, "Technical request is not in assigned status");
        }

        technicalRequest.Status = TechnicalRequestStatus.InProgress;
        technicalRequest.AcceptedAt = DateTime.UtcNow;
        technicalRequest.WorkStartedAt = DateTime.UtcNow;

        await _technicalRequestRepository.UpdateAsync(technicalRequest);

        // Update team availability
        var team = await _teamRepository.GetByIdAsync(teamId);
        if (team != null)
        {
            team.Availability = TechnicalTeamAvailability.Busy;
            await _teamRepository.UpdateAsync(team);
        }

        var result = await _technicalRequestRepository.GetByIdAsync(
            id, includeUser: true, includeBoat: true, includeAssignedTeam: true);
        return (result == null ? null : EntityMappers.ToTechnicalRequestDto(result), null);
    }

    /// <summary>
    /// Updates work progress and completes the request (team action).
    /// </summary>
    public async Task<(TechnicalRequestDto? Request, string? Error)> UpdateWorkProgressAsync(
        Guid id,
        Guid teamId,
        TechnicalRequestTeamUpdateRequest request)
    {
        var technicalRequest = await _technicalRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        if (technicalRequest == null)
        {
            return (null, "Technical request not found");
        }

        if (technicalRequest.AssignedTeamId != teamId)
        {
            return (null, "This request is not assigned to your team");
        }

        if (technicalRequest.Status != TechnicalRequestStatus.InProgress)
        {
            return (null, "Technical request is not in progress");
        }

        // Update fields
        technicalRequest.ActualHours = request.ActualHours;
        technicalRequest.FinalCost = request.FinalCost ?? technicalRequest.FinalCost;
        technicalRequest.TeamNotes = request.TeamNotes;
        technicalRequest.PartsUsed = request.PartsUsed;

        // Handle completion
        if (request.Status == TechnicalRequestStatus.Completed)
        {
            technicalRequest.Status = TechnicalRequestStatus.Completed;
            technicalRequest.CompletedAt = DateTime.UtcNow;

            // Update team availability back to available
            var team = await _teamRepository.GetByIdAsync(teamId);
            if (team != null)
            {
                team.Availability = TechnicalTeamAvailability.Available;
                await _teamRepository.UpdateAsync(team);
            }
        }

        await _technicalRequestRepository.UpdateAsync(technicalRequest);

        var result = await _technicalRequestRepository.GetByIdAsync(
            id, includeUser: true, includeBoat: true, includeAssignedTeam: true);
        return (result == null ? null : EntityMappers.ToTechnicalRequestDto(result), null);
    }

    /// <summary>
    /// Cancels a technical request (by owner).
    /// </summary>
    public async Task<(bool Success, string? Error)> CancelAsync(Guid id, Guid userId)
    {
        var technicalRequest = await _technicalRequestRepository.GetByIdAsync(id);
        if (technicalRequest == null)
        {
            return (false, "Technical request not found");
        }

        if (technicalRequest.UserId != userId)
        {
            return (false, "You can only cancel your own technical requests");
        }

        // Can only cancel if not yet in progress
        if (technicalRequest.Status == TechnicalRequestStatus.InProgress ||
            technicalRequest.Status == TechnicalRequestStatus.Completed)
        {
            return (false, "Cannot cancel a technical request that is in progress or completed");
        }

        technicalRequest.Status = TechnicalRequestStatus.Cancelled;
        await _technicalRequestRepository.UpdateAsync(technicalRequest);

        return (true, null);
    }
}
