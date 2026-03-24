using MarinaHarborOps.Core.DTOs.ServiceRequests;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for handling service requests (water, waste, fuel, cleaning, etc.).
/// </summary>
public class ServiceRequestService
{
    private readonly ServiceRequestRepository _serviceRequestRepository;
    private readonly BoatRepository _boatRepository;
    private readonly BookingRepository _bookingRepository;
    private readonly PricingConfigurationRepository _pricingRepository;

    public ServiceRequestService(
        ServiceRequestRepository serviceRequestRepository,
        BoatRepository boatRepository,
        BookingRepository bookingRepository,
        PricingConfigurationRepository pricingRepository)
    {
        _serviceRequestRepository = serviceRequestRepository;
        _boatRepository = boatRepository;
        _bookingRepository = bookingRepository;
        _pricingRepository = pricingRepository;
    }

    /// <summary>
    /// Gets a service request by ID.
    /// </summary>
    public async Task<ServiceRequestDto?> GetByIdAsync(Guid id)
    {
        var request = await _serviceRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        return request == null ? null : EntityMappers.ToServiceRequestDto(request);
    }

    /// <summary>
    /// Gets all service requests with pagination.
    /// </summary>
    public async Task<ServiceRequestListResponse> GetAllAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var requests = await _serviceRequestRepository.GetAllAsync(skip, pageSize);
        var totalCount = requests.Count;

        return new ServiceRequestListResponse
        {
            Items = requests.Select(EntityMappers.ToServiceRequestListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets service requests for a specific user.
    /// </summary>
    public async Task<ServiceRequestListResponse> GetByUserAsync(Guid userId, int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var requests = await _serviceRequestRepository.GetByUserIdAsync(userId, skip, pageSize);
        var totalCount = requests.Count;

        return new ServiceRequestListResponse
        {
            Items = requests.Select(EntityMappers.ToServiceRequestListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets service requests by status.
    /// </summary>
    public async Task<List<ServiceRequestListItemDto>> GetByStatusAsync(ServiceRequestStatus status)
    {
        var requests = await _serviceRequestRepository.GetByStatusAsync(status);
        return requests.Select(EntityMappers.ToServiceRequestListItemDto).ToList();
    }

    /// <summary>
    /// Gets service requests for a specific booking.
    /// </summary>
    public async Task<List<ServiceRequestDto>> GetByBookingAsync(Guid bookingId)
    {
        var requests = await _serviceRequestRepository.GetByBookingIdAsync(bookingId);
        return requests.Select(EntityMappers.ToServiceRequestDto).ToList();
    }

    /// <summary>
    /// Creates a new service request.
    /// </summary>
    public async Task<(ServiceRequestDto? Request, string? Error)> CreateAsync(Guid userId, CreateServiceRequestRequest request)
    {
        // Validate boat exists and belongs to user
        var boat = await _boatRepository.GetByIdAsync(request.BoatId);
        if (boat == null)
        {
            return (null, "Boat not found");
        }

        if (boat.OwnerId != userId)
        {
            return (null, "You can only request services for your own boats");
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
                return (null, "You can only request services for your own bookings");
            }
        }

        // Calculate estimated price based on service type and quantity
        var pricing = await _pricingRepository.GetActiveAsync();
        var estimatedPrice = CalculateEstimatedPrice(request.ServiceType, request.Quantity, pricing);

        var serviceRequest = EntityMappers.ToServiceRequest(request, userId);
        serviceRequest.Price = estimatedPrice;

        var createdRequest = await _serviceRequestRepository.AddAsync(serviceRequest);

        var result = await _serviceRequestRepository.GetByIdAsync(createdRequest.Id, includeUser: true, includeBoat: true);
        return (result == null ? null : EntityMappers.ToServiceRequestDto(result), null);
    }

    /// <summary>
    /// Updates a service request (by owner).
    /// </summary>
    public async Task<(ServiceRequestDto? Request, string? Error)> UpdateAsync(Guid id, Guid userId, UpdateServiceRequestRequest request)
    {
        var serviceRequest = await _serviceRequestRepository.GetByIdAsync(id);
        if (serviceRequest == null)
        {
            return (null, "Service request not found");
        }

        if (serviceRequest.UserId != userId)
        {
            return (null, "You can only update your own service requests");
        }

        if (serviceRequest.Status != ServiceRequestStatus.Pending)
        {
            return (null, "Can only update pending service requests");
        }

        // Update fields
        serviceRequest.ServiceType = request.ServiceType;
        serviceRequest.Description = request.Description;
        serviceRequest.RequestedDateTime = request.RequestedDateTime;
        serviceRequest.Quantity = request.Quantity;
        serviceRequest.Unit = request.Unit;
        serviceRequest.Notes = request.Notes;

        // Recalculate price
        var pricing = await _pricingRepository.GetActiveAsync();
        serviceRequest.Price = CalculateEstimatedPrice(serviceRequest.ServiceType, serviceRequest.Quantity, pricing);

        await _serviceRequestRepository.UpdateAsync(serviceRequest);

        var result = await _serviceRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        return (result == null ? null : EntityMappers.ToServiceRequestDto(result), null);
    }

    /// <summary>
    /// Updates service request status (operator action).
    /// </summary>
    public async Task<(ServiceRequestDto? Request, string? Error)> UpdateStatusAsync(
        Guid id,
        ServiceRequestStatusUpdateRequest request)
    {
        var serviceRequest = await _serviceRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        if (serviceRequest == null)
        {
            return (null, "Service request not found");
        }

        // Validate status transitions
        if (!IsValidStatusTransition(serviceRequest.Status, request.Status))
        {
            return (null, $"Cannot transition from {serviceRequest.Status} to {request.Status}");
        }

        serviceRequest.Status = request.Status;

        // Update price if provided
        if (request.Price.HasValue)
        {
            serviceRequest.Price = request.Price.Value;
        }

        // Update actual quantity if provided
        if (request.ActualQuantity.HasValue)
        {
            serviceRequest.Quantity = request.ActualQuantity;
        }

        // Add operator notes
        if (!string.IsNullOrEmpty(request.OperatorNotes))
        {
            serviceRequest.OperatorNotes = request.OperatorNotes;
        }

        // Set timestamps based on status
        if (request.Status == ServiceRequestStatus.InProgress && !serviceRequest.StartedAt.HasValue)
        {
            serviceRequest.StartedAt = DateTime.UtcNow;
        }
        else if (request.Status == ServiceRequestStatus.Completed)
        {
            serviceRequest.CompletedAt = DateTime.UtcNow;
        }

        await _serviceRequestRepository.UpdateAsync(serviceRequest);

        var result = await _serviceRequestRepository.GetByIdAsync(id, includeUser: true, includeBoat: true);
        return (result == null ? null : EntityMappers.ToServiceRequestDto(result), null);
    }

    /// <summary>
    /// Cancels a service request.
    /// </summary>
    public async Task<(bool Success, string? Error)> CancelAsync(Guid id, Guid userId)
    {
        var serviceRequest = await _serviceRequestRepository.GetByIdAsync(id);
        if (serviceRequest == null)
        {
            return (false, "Service request not found");
        }

        if (serviceRequest.UserId != userId)
        {
            return (false, "You can only cancel your own service requests");
        }

        if (serviceRequest.Status != ServiceRequestStatus.Pending)
        {
            return (false, "Can only cancel pending service requests");
        }

        serviceRequest.Status = ServiceRequestStatus.Cancelled;
        await _serviceRequestRepository.UpdateAsync(serviceRequest);

        return (true, null);
    }

    /// <summary>
    /// Calculates estimated price based on service type and quantity.
    /// </summary>
    private decimal CalculateEstimatedPrice(ServiceType serviceType, decimal? quantity, PricingConfiguration? pricing)
    {
        if (pricing == null) return 0;

        return serviceType switch
        {
            ServiceType.WaterFilling => pricing.WaterPricePerLiter * (quantity ?? 0),
            ServiceType.WasteDisposal => pricing.WasteDisposalPricePerKg * (quantity ?? 0),
            ServiceType.FuelRefilling => pricing.FuelPricePerLiter * (quantity ?? 0),
            ServiceType.ElectricityConnection => pricing.ElectricityPricePerKwh * (quantity ?? 0),
            ServiceType.Cleaning => pricing.CleaningBasePrice,
            ServiceType.TechnicalSupport => pricing.TechnicalSupportHourlyRate * (quantity ?? 1),
            _ => 0
        };
    }

    /// <summary>
    /// Validates if a status transition is allowed.
    /// </summary>
    private static bool IsValidStatusTransition(ServiceRequestStatus current, ServiceRequestStatus target)
    {
        return current switch
        {
            ServiceRequestStatus.Pending => target is ServiceRequestStatus.InProgress or ServiceRequestStatus.Cancelled,
            ServiceRequestStatus.InProgress => target is ServiceRequestStatus.Completed,
            _ => false
        };
    }
}
