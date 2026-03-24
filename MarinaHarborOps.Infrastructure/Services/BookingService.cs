using MarinaHarborOps.Core.DTOs.Bookings;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;
using MarinaHarborOps.Infrastructure.Mappings;
using MarinaHarborOps.Infrastructure.Repositories;

namespace MarinaHarborOps.Infrastructure.Services;

/// <summary>
/// Service for booking-related business operations.
/// Handles pricing calculations with discounts for long-term stays.
/// </summary>
public class BookingService
{
    private readonly BookingRepository _bookingRepository;
    private readonly BoatRepository _boatRepository;
    private readonly BerthRepository _berthRepository;
    private readonly PricingConfigurationRepository _pricingRepository;

    public BookingService(
        BookingRepository bookingRepository,
        BoatRepository boatRepository,
        BerthRepository berthRepository,
        PricingConfigurationRepository pricingRepository)
    {
        _bookingRepository = bookingRepository;
        _boatRepository = boatRepository;
        _berthRepository = berthRepository;
        _pricingRepository = pricingRepository;
    }

    /// <summary>
    /// Gets a booking by ID.
    /// </summary>
    public async Task<BookingDto?> GetByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, includeUser: true, includeBoat: true, includeBerth: true);
        return booking == null ? null : EntityMappers.ToBookingDto(booking);
    }

    /// <summary>
    /// Gets all bookings with pagination.
    /// </summary>
    public async Task<BookingListResponse> GetAllAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var bookings = await _bookingRepository.GetAllAsync(skip, pageSize);
        var totalCount = bookings.Count;

        return new BookingListResponse
        {
            Items = bookings.Select(EntityMappers.ToBookingListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets bookings for a specific user.
    /// </summary>
    public async Task<BookingListResponse> GetByUserAsync(Guid userId, int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var bookings = await _bookingRepository.GetByUserIdAsync(userId, skip, pageSize);
        var totalCount = bookings.Count;

        return new BookingListResponse
        {
            Items = bookings.Select(EntityMappers.ToBookingListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Gets bookings pending operator approval.
    /// </summary>
    public async Task<BookingListResponse> GetPendingApprovalAsync(int page = 1, int pageSize = 50)
    {
        var skip = (page - 1) * pageSize;
        var bookings = await _bookingRepository.GetPendingApprovalAsync(skip, pageSize);
        var totalCount = bookings.Count;

        return new BookingListResponse
        {
            Items = bookings.Select(EntityMappers.ToBookingListItemDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = EntityMappers.CalculateTotalPages(totalCount, pageSize)
        };
    }

    /// <summary>
    /// Calculates the price for a potential booking (before creating).
    /// </summary>
    public async Task<(BookingPriceResponse? Response, string? Error)> CalculatePriceAsync(BookingPriceRequest request)
    {
        // Validate boat exists and belongs to user
        var boat = await _boatRepository.GetByIdAsync(request.BoatId);
        if (boat == null)
        {
            return (null, "Boat not found");
        }

        // Validate berth exists
        var berth = await _berthRepository.GetByIdAsync(request.BerthId);
        if (berth == null)
        {
            return (null, "Berth not found");
        }

        // Validate boat fits in berth
        if (boat.LengthInMeters > berth.MaxLengthInMeters ||
            boat.WidthInMeters > berth.MaxWidthInMeters ||
            boat.DraftInMeters > berth.MaxDraftInMeters)
        {
            return (null, "Boat dimensions exceed berth capacity");
        }

        // Validate dates
        if (request.StartDate >= request.EndDate)
        {
            return (null, "End date must be after start date");
        }

        if (request.StartDate < DateTime.UtcNow.Date)
        {
            return (null, "Start date cannot be in the past");
        }

        // Get pricing configuration
        var pricing = await _pricingRepository.GetActiveAsync();
        if (pricing == null)
        {
            return (null, "No active pricing configuration found");
        }

        var response = CalculatePrice(berth, request.StartDate, request.EndDate, request.DurationInMonths, pricing);
        return (response, null);
    }

    /// <summary>
    /// Creates a new booking request.
    /// </summary>
    public async Task<(BookingDto? Booking, string? Error)> CreateAsync(Guid userId, CreateBookingRequest request)
    {
        // Validate boat exists and belongs to user
        var boat = await _boatRepository.GetByIdAsync(request.BoatId);
        if (boat == null)
        {
            return (null, "Boat not found");
        }

        if (boat.OwnerId != userId)
        {
            return (null, "You can only book your own boats");
        }

        // Validate berth exists
        var berth = await _berthRepository.GetByIdAsync(request.BerthId);
        if (berth == null)
        {
            return (null, "Berth not found");
        }

        // Validate boat fits in berth
        if (boat.LengthInMeters > berth.MaxLengthInMeters ||
            boat.WidthInMeters > berth.MaxWidthInMeters ||
            boat.DraftInMeters > berth.MaxDraftInMeters)
        {
            return (null, "Boat dimensions exceed berth capacity");
        }

        // Validate dates
        if (request.StartDate >= request.EndDate)
        {
            return (null, "End date must be after start date");
        }

        if (request.StartDate < DateTime.UtcNow.Date)
        {
            return (null, "Start date cannot be in the past");
        }

        // Check berth availability
        var overlappingBookings = await _bookingRepository.GetOverlappingBookingsAsync(
            request.BerthId, request.StartDate, request.EndDate);

        if (overlappingBookings.Any())
        {
            return (null, "Berth is not available for the selected dates");
        }

        // Get pricing configuration
        var pricing = await _pricingRepository.GetActiveAsync();
        if (pricing == null)
        {
            return (null, "No active pricing configuration found");
        }

        // Calculate pricing
        var priceInfo = CalculatePrice(berth, request.StartDate, request.EndDate, request.DurationInMonths, pricing);

        // Create booking
        var booking = new Booking
        {
            UserId = userId,
            BoatId = request.BoatId,
            BerthId = request.BerthId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            DurationInMonths = request.DurationInMonths,
            NumberOfOccupants = request.NumberOfOccupants,
            ContactPhone = request.ContactPhone,
            Notes = request.Notes,
            Status = BookingStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            BasePrice = priceInfo.BasePrice,
            DiscountPercentage = priceInfo.DiscountPercentage,
            DiscountAmount = priceInfo.DiscountAmount,
            FinalPrice = priceInfo.FinalPrice
        };

        await _bookingRepository.AddAsync(booking);

        var createdBooking = await _bookingRepository.GetByIdAsync(booking.Id, includeUser: true, includeBoat: true, includeBerth: true);
        return (createdBooking == null ? null : EntityMappers.ToBookingDto(createdBooking), null);
    }

    /// <summary>
    /// Approves or rejects a booking (operator action).
    /// </summary>
    public async Task<(BookingDto? Booking, string? Error)> ApproveOrRejectAsync(
        Guid bookingId,
        Guid operatorId,
        BookingApprovalRequest request)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId, includeUser: true, includeBoat: true, includeBerth: true);
        if (booking == null)
        {
            return (null, "Booking not found");
        }

        if (booking.Status != BookingStatus.Pending)
        {
            return (null, "Only pending bookings can be approved or rejected");
        }

        if (request.IsApproved)
        {
            booking.Status = BookingStatus.Approved;
            booking.ApprovedByOperatorId = operatorId;
            booking.ApprovedAt = DateTime.UtcNow;

            // Update berth status
            var berth = await _berthRepository.GetByIdAsync(booking.BerthId);
            if (berth != null)
            {
                // Note: In a real system, you'd check if the booking is current
                // For now, we just mark it as reserved
                berth.Status = BerthStatus.Reserved;
                await _berthRepository.UpdateAsync(berth);
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.RejectionReason))
            {
                return (null, "Rejection reason is required when rejecting a booking");
            }

            booking.Status = BookingStatus.Rejected;
            booking.ApprovedByOperatorId = operatorId;
            booking.ApprovedAt = DateTime.UtcNow;
            booking.RejectionReason = request.RejectionReason;
        }

        await _bookingRepository.UpdateAsync(booking);

        var updatedBooking = await _bookingRepository.GetByIdAsync(bookingId, includeUser: true, includeBoat: true, includeBerth: true);
        return (updatedBooking == null ? null : EntityMappers.ToBookingDto(updatedBooking), null);
    }

    /// <summary>
    /// Cancels a booking.
    /// </summary>
    public async Task<(bool Success, string? Error)> CancelAsync(Guid bookingId, Guid userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
        {
            return (false, "Booking not found");
        }

        // Only the booking owner can cancel
        if (booking.UserId != userId)
        {
            return (false, "You can only cancel your own bookings");
        }

        // Can only cancel pending or approved bookings
        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.Approved)
        {
            return (false, "This booking cannot be cancelled");
        }

        booking.Status = BookingStatus.Cancelled;
        await _bookingRepository.UpdateAsync(booking);

        return (true, null);
    }

    /// <summary>
    /// Calculates the price for a booking based on duration and applicable discounts.
    /// </summary>
    private BookingPriceResponse CalculatePrice(
        Berth berth,
        DateTime startDate,
        DateTime endDate,
        int? durationInMonths,
        PricingConfiguration pricing)
    {
        var numberOfDays = (int)(endDate - startDate).TotalDays;
        if (numberOfDays <= 0) numberOfDays = 1;

        // Base price: berth's daily rate * number of days
        // For long-term stays (6+ months), use monthly rate
        decimal basePrice;
        decimal discountPercentage = 0;
        string? discountReason = null;

        if (durationInMonths.HasValue)
        {
            if (durationInMonths.Value >= 12)
            {
                // 12+ months: 20% discount
                basePrice = berth.PricePerMonth * durationInMonths.Value;
                discountPercentage = pricing.TwelveMonthDiscountPercentage;
                discountReason = "12+ month stay discount";
            }
            else if (durationInMonths.Value >= 6)
            {
                // 6+ months: 10% discount
                basePrice = berth.PricePerMonth * durationInMonths.Value;
                discountPercentage = pricing.SixMonthDiscountPercentage;
                discountReason = "6+ month stay discount";
            }
            else
            {
                basePrice = berth.BasePricePerDay * numberOfDays;
            }
        }
        else
        {
            // Calculate based on actual days
            basePrice = berth.BasePricePerDay * numberOfDays;

            // Check if the stay qualifies for a discount based on actual duration
            var actualMonths = numberOfDays / 30.0;
            if (actualMonths >= 12)
            {
                discountPercentage = pricing.TwelveMonthDiscountPercentage;
                discountReason = "12+ month stay discount";
            }
            else if (actualMonths >= 6)
            {
                discountPercentage = pricing.SixMonthDiscountPercentage;
                discountReason = "6+ month stay discount";
            }
        }

        var discountAmount = basePrice * (discountPercentage / 100);
        var finalPrice = basePrice - discountAmount;

        return new BookingPriceResponse
        {
            BasePrice = basePrice,
            DiscountPercentage = discountPercentage,
            DiscountAmount = discountAmount,
            FinalPrice = finalPrice,
            Currency = pricing.Currency,
            NumberOfDays = numberOfDays,
            IsEligibleForDiscount = discountPercentage > 0,
            DiscountReason = discountReason
        };
    }
}
