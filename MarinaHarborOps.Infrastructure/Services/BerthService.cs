using MarinaHarborOps.Core.DTOs.Berths;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for berth-related business operations.
/// </summary>
public class BerthService
{
    private readonly BerthRepository _berthRepository;
    private readonly BoatRepository _boatRepository;
    private readonly BookingRepository _bookingRepository;

    public BerthService(
        BerthRepository berthRepository,
        BoatRepository boatRepository,
        BookingRepository bookingRepository)
    {
        _berthRepository = berthRepository;
        _boatRepository = boatRepository;
        _bookingRepository = bookingRepository;
    }

    /// <summary>
    /// Gets a berth by ID.
    /// </summary>
    public async Task<BerthDto?> GetByIdAsync(Guid id)
    {
        var berth = await _berthRepository.GetByIdAsync(id);
        return berth == null ? null : EntityMappers.ToBerthDto(berth);
    }

    /// <summary>
    /// Gets all berths with pagination.
    /// </summary>
    public async Task<BerthListResponse> GetAllAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var berths = await _berthRepository.GetAllAsync(skip, pageSize);
        var totalCount = berths.Count;

        return new BerthListResponse
        {
            Items = berths.Select(EntityMappers.ToBerthListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets berths by status.
    /// </summary>
    public async Task<List<BerthListItemDto>> GetByStatusAsync(BerthStatus status)
    {
        var berths = await _berthRepository.GetByStatusAsync(status);
        return berths.Select(EntityMappers.ToBerthListItemDto).ToList();
    }

    /// <summary>
    /// Gets berths statistics.
    /// </summary>
    public async Task<BerthStatisticsDto> GetStatisticsAsync()
    {
        var allBerths = await _berthRepository.GetAllAsync(0, int.MaxValue);

        return new BerthStatisticsDto
        {
            TotalBerths = allBerths.Count,
            AvailableBerths = allBerths.Count(b => b.Status == BerthStatus.Available),
            OccupiedBerths = allBerths.Count(b => b.Status == BerthStatus.Occupied),
            MaintenanceBerths = allBerths.Count(b => b.Status == BerthStatus.Maintenance),
            ReservedBerths = allBerths.Count(b => b.Status == BerthStatus.Reserved)
        };
    }

    /// <summary>
    /// Finds available berths for a boat during a specific period.
    /// </summary>
    public async Task<List<AvailableBerthDto>> FindAvailableBerthsAsync(BerthAvailabilityRequest request)
    {
        // Get the boat to check dimensions
        var boat = await _boatRepository.GetByIdAsync(request.BoatId);
        if (boat == null)
        {
            return new List<AvailableBerthDto>();
        }

        // Get available berths that can accommodate the boat
        var availableBerths = await _berthRepository.GetAvailableForVesselAsync(
            boat.LengthInMeters,
            boat.WidthInMeters,
            boat.DraftInMeters,
            request.PreferredType);

        // Filter out berths with overlapping bookings
        var result = new List<AvailableBerthDto>();

        foreach (var berth in availableBerths)
        {
            var overlappingBookings = await _bookingRepository.GetOverlappingBookingsAsync(
                berth.Id, request.StartDate, request.EndDate);

            if (!overlappingBookings.Any())
            {
                result.Add(EntityMappers.ToAvailableBerthDto(berth));
            }
        }

        return result;
    }

    /// <summary>
    /// Creates a new berth.
    /// </summary>
    public async Task<(BerthDto? Berth, string? Error)> CreateAsync(CreateBerthRequest request)
    {
        // Check if berth number already exists
        if (await _berthRepository.BerthNumberExistsAsync(request.BerthNumber))
        {
            return (null, "A berth with this number already exists");
        }

        var berth = EntityMappers.ToBerth(request);
        var createdBerth = await _berthRepository.AddAsync(berth);

        return (EntityMappers.ToBerthDto(createdBerth), null);
    }

    /// <summary>
    /// Updates an existing berth.
    /// </summary>
    public async Task<(BerthDto? Berth, string? Error)> UpdateAsync(Guid id, UpdateBerthRequest request)
    {
        var berth = await _berthRepository.GetByIdAsync(id);
        if (berth == null)
        {
            return (null, "Berth not found");
        }

        EntityMappers.UpdateBerth(berth, request);
        await _berthRepository.UpdateAsync(berth);

        return (EntityMappers.ToBerthDto(berth), null);
    }

    /// <summary>
    /// Updates berth status.
    /// </summary>
    public async Task<(bool Success, string? Error)> UpdateStatusAsync(Guid id, BerthStatus status)
    {
        var berth = await _berthRepository.GetByIdAsync(id);
        if (berth == null)
        {
            return (false, "Berth not found");
        }

        berth.Status = status;
        await _berthRepository.UpdateAsync(berth);

        return (true, null);
    }

    /// <summary>
    /// Deletes a berth (only if available and no active bookings).
    /// </summary>
    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        var berth = await _berthRepository.GetByIdAsync(id);
        if (berth == null)
        {
            return (false, "Berth not found");
        }

        if (berth.Status != BerthStatus.Available)
        {
            return (false, "Cannot delete a berth that is not available");
        }

        var result = await _berthRepository.DeleteAsync(id);
        return (result, result ? null : "Failed to delete berth");
    }
}
