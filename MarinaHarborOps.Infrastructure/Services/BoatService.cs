using MarinaHarborOps.Core.DTOs.Boats;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for boat-related business operations.
/// </summary>
public class BoatService
{
    private readonly BoatRepository _boatRepository;

    public BoatService(BoatRepository boatRepository)
    {
        _boatRepository = boatRepository;
    }

    /// <summary>
    /// Gets a boat by ID.
    /// </summary>
    public async Task<BoatDto?> GetByIdAsync(Guid id)
    {
        var boat = await _boatRepository.GetByIdAsync(id, includeOwner: true);
        return boat == null ? null : EntityMappers.ToBoatDto(boat);
    }

    /// <summary>
    /// Gets all boats with pagination.
    /// </summary>
    public async Task<BoatListResponse> GetAllAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var boats = await _boatRepository.GetAllAsync(skip, pageSize);
        var totalCount = boats.Count; // In real app, you'd have a separate count query

        return new BoatListResponse
        {
            Items = boats.Select(EntityMappers.ToBoatListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets all boats for a specific owner.
    /// </summary>
    public async Task<List<BoatListItemDto>> GetByOwnerAsync(Guid ownerId)
    {
        var boats = await _boatRepository.GetByOwnerIdAsync(ownerId);
        return boats.Select(EntityMappers.ToBoatListItemDto).ToList();
    }

    /// <summary>
    /// Creates a new boat.
    /// </summary>
    public async Task<(BoatDto? Boat, string? Error)> CreateAsync(Guid ownerId, CreateBoatRequest request)
    {
        // Validate registration number is unique
        if (await _boatRepository.RegistrationNumberExistsAsync(request.RegistrationNumber))
        {
            return (null, "A boat with this registration number already exists");
        }

        var boat = EntityMappers.ToBoat(request, ownerId);
        var createdBoat = await _boatRepository.AddAsync(boat);

        // Fetch with owner for the response
        var boatWithOwner = await _boatRepository.GetByIdAsync(createdBoat.Id, includeOwner: true);
        return (boatWithOwner == null ? null : EntityMappers.ToBoatDto(boatWithOwner), null);
    }

    /// <summary>
    /// Updates an existing boat.
    /// </summary>
    public async Task<(BoatDto? Boat, string? Error)> UpdateAsync(Guid id, Guid userId, UpdateBoatRequest request)
    {
        var boat = await _boatRepository.GetByIdAsync(id, includeOwner: true);
        if (boat == null)
        {
            return (null, "Boat not found");
        }

        // Verify ownership
        if (boat.OwnerId != userId)
        {
            return (null, "You can only update your own boats");
        }

        EntityMappers.UpdateBoat(boat, request);
        await _boatRepository.UpdateAsync(boat);

        var updatedBoat = await _boatRepository.GetByIdAsync(id, includeOwner: true);
        return (updatedBoat == null ? null : EntityMappers.ToBoatDto(updatedBoat), null);
    }

    /// <summary>
    /// Deletes a boat.
    /// </summary>
    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id, Guid userId)
    {
        var boat = await _boatRepository.GetByIdAsync(id);
        if (boat == null)
        {
            return (false, "Boat not found");
        }

        // Verify ownership
        if (boat.OwnerId != userId)
        {
            return (false, "You can only delete your own boats");
        }

        var result = await _boatRepository.DeleteAsync(id);
        return (result, result ? null : "Failed to delete boat");
    }

    /// <summary>
    /// Searches boats by name or registration number.
    /// </summary>
    public async Task<BoatListResponse> SearchAsync(string searchTerm, int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var boats = await _boatRepository.SearchAsync(searchTerm, skip, pageSize);
        var totalCount = boats.Count;

        return new BoatListResponse
        {
            Items = boats.Select(EntityMappers.ToBoatListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }
}
