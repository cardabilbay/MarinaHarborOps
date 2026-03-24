using MarinaHarborOps.Core.DTOs.Auth;
using MarinaHarborOps.Core.DTOs.Berths;
using MarinaHarborOps.Core.DTOs.Boats;
using MarinaHarborOps.Core.DTOs.Bookings;
using MarinaHarborOps.Core.DTOs.Pricing;
using MarinaHarborOps.Core.DTOs.ServiceRequests;
using MarinaHarborOps.Core.DTOs.TechnicalRequests;
using MarinaHarborOps.Core.DTOs.TechnicalTeams;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Mappings;

/// <summary>
/// Manual mappers for converting between entities and DTOs.
/// No AutoMapper - all mappings are explicit and type-safe.
/// </summary>
public static class EntityMappers
{
    #region Auth Mappers

    public static UserDto ToUserDto(AppUser user, List<string> roles)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Roles = roles,
            IsActive = user.IsActive
        };
    }

    public static UserProfileDto ToUserProfileDto(AppUser user, List<string> roles)
    {
        return new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Roles = roles,
            IsActive = user.IsActive,
            EmergencyPhoneNumber = user.EmergencyPhoneNumber,
            Address = user.Address,
            City = user.City,
            Country = user.Country,
            PostalCode = user.PostalCode,
            ProfilePictureUrl = user.ProfilePictureUrl,
            CompanyName = user.CompanyName,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }

    #endregion

    #region Boat Mappers

    public static BoatDto ToBoatDto(Boat boat)
    {
        return new BoatDto
        {
            Id = boat.Id,
            Name = boat.Name,
            RegistrationNumber = boat.RegistrationNumber,
            Type = boat.Type,
            TypeDisplay = boat.Type.ToString(),
            LengthInMeters = boat.LengthInMeters,
            WidthInMeters = boat.WidthInMeters,
            DraftInMeters = boat.DraftInMeters,
            WeightInTonnes = boat.WeightInTonnes,
            YearBuilt = boat.YearBuilt,
            Manufacturer = boat.Manufacturer,
            Model = boat.Model,
            EngineType = boat.EngineType,
            OwnerId = boat.OwnerId,
            OwnerName = boat.Owner?.FullName ?? string.Empty,
            CreatedAt = boat.CreatedAt
        };
    }

    public static BoatListItemDto ToBoatListItemDto(Boat boat)
    {
        return new BoatListItemDto
        {
            Id = boat.Id,
            Name = boat.Name,
            RegistrationNumber = boat.RegistrationNumber,
            Type = boat.Type,
            TypeDisplay = boat.Type.ToString(),
            LengthInMeters = boat.LengthInMeters,
            OwnerName = boat.Owner?.FullName ?? string.Empty
        };
    }

    public static Boat ToBoat(CreateBoatRequest request, Guid ownerId)
    {
        return new Boat
        {
            Name = request.Name,
            RegistrationNumber = request.RegistrationNumber,
            Type = request.Type,
            LengthInMeters = request.LengthInMeters,
            WidthInMeters = request.WidthInMeters,
            DraftInMeters = request.DraftInMeters,
            WeightInTonnes = request.WeightInTonnes,
            YearBuilt = request.YearBuilt,
            Manufacturer = request.Manufacturer,
            Model = request.Model,
            EngineType = request.EngineType,
            OwnerId = ownerId
        };
    }

    public static void UpdateBoat(Boat boat, UpdateBoatRequest request)
    {
        boat.Name = request.Name;
        boat.Type = request.Type;
        boat.LengthInMeters = request.LengthInMeters;
        boat.WidthInMeters = request.WidthInMeters;
        boat.DraftInMeters = request.DraftInMeters;
        boat.WeightInTonnes = request.WeightInTonnes;
        boat.YearBuilt = request.YearBuilt;
        boat.Manufacturer = request.Manufacturer;
        boat.Model = request.Model;
        boat.EngineType = request.EngineType;
    }

    #endregion

    #region Berth Mappers

    public static BerthDto ToBerthDto(Berth berth)
    {
        return new BerthDto
        {
            Id = berth.Id,
            BerthNumber = berth.BerthNumber,
            Type = berth.Type,
            TypeDisplay = berth.Type.ToString(),
            Status = berth.Status,
            StatusDisplay = berth.Status.ToString(),
            MaxLengthInMeters = berth.MaxLengthInMeters,
            MaxWidthInMeters = berth.MaxWidthInMeters,
            MaxDraftInMeters = berth.MaxDraftInMeters,
            BasePricePerDay = berth.BasePricePerDay,
            PricePerMonth = berth.PricePerMonth,
            HasElectricity = berth.HasElectricity,
            HasWater = berth.HasWater,
            HasFuel = berth.HasFuel,
            Section = berth.Section,
            Notes = berth.Notes,
            CreatedAt = berth.CreatedAt
        };
    }

    public static BerthListItemDto ToBerthListItemDto(Berth berth)
    {
        return new BerthListItemDto
        {
            Id = berth.Id,
            BerthNumber = berth.BerthNumber,
            Type = berth.Type,
            TypeDisplay = berth.Type.ToString(),
            Status = berth.Status,
            StatusDisplay = berth.Status.ToString(),
            MaxLengthInMeters = berth.MaxLengthInMeters,
            BasePricePerDay = berth.BasePricePerDay,
            Section = berth.Section
        };
    }

    public static AvailableBerthDto ToAvailableBerthDto(Berth berth)
    {
        return new AvailableBerthDto
        {
            Id = berth.Id,
            BerthNumber = berth.BerthNumber,
            Type = berth.Type,
            TypeDisplay = berth.Type.ToString(),
            MaxLengthInMeters = berth.MaxLengthInMeters,
            MaxWidthInMeters = berth.MaxWidthInMeters,
            MaxDraftInMeters = berth.MaxDraftInMeters,
            BasePricePerDay = berth.BasePricePerDay,
            PricePerMonth = berth.PricePerMonth,
            HasElectricity = berth.HasElectricity,
            HasWater = berth.HasWater,
            HasFuel = berth.HasFuel,
            Section = berth.Section
        };
    }

    public static Berth ToBerth(CreateBerthRequest request)
    {
        return new Berth
        {
            BerthNumber = request.BerthNumber,
            Type = request.Type,
            Status = BerthStatus.Available,
            MaxLengthInMeters = request.MaxLengthInMeters,
            MaxWidthInMeters = request.MaxWidthInMeters,
            MaxDraftInMeters = request.MaxDraftInMeters,
            BasePricePerDay = request.BasePricePerDay,
            PricePerMonth = request.PricePerMonth,
            HasElectricity = request.HasElectricity,
            HasWater = request.HasWater,
            HasFuel = request.HasFuel,
            Section = request.Section,
            Notes = request.Notes
        };
    }

    public static void UpdateBerth(Berth berth, UpdateBerthRequest request)
    {
        berth.Type = request.Type;
        berth.Status = request.Status;
        berth.MaxLengthInMeters = request.MaxLengthInMeters;
        berth.MaxWidthInMeters = request.MaxWidthInMeters;
        berth.MaxDraftInMeters = request.MaxDraftInMeters;
        berth.BasePricePerDay = request.BasePricePerDay;
        berth.PricePerMonth = request.PricePerMonth;
        berth.HasElectricity = request.HasElectricity;
        berth.HasWater = request.HasWater;
        berth.HasFuel = request.HasFuel;
        berth.Section = request.Section;
        berth.Notes = request.Notes;
    }

    #endregion

    #region Booking Mappers

    public static BookingDto ToBookingDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = booking.User?.FullName ?? string.Empty,
            BoatId = booking.BoatId,
            BoatName = booking.Boat?.Name ?? string.Empty,
            BoatRegistrationNumber = booking.Boat?.RegistrationNumber ?? string.Empty,
            BerthId = booking.BerthId,
            BerthNumber = booking.Berth?.BerthNumber ?? string.Empty,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            DurationInMonths = booking.DurationInMonths,
            NumberOfDays = (int)(booking.EndDate - booking.StartDate).TotalDays,
            Status = booking.Status,
            StatusDisplay = booking.Status.ToString(),
            BasePrice = booking.BasePrice,
            DiscountPercentage = booking.DiscountPercentage,
            DiscountAmount = booking.DiscountAmount,
            FinalPrice = booking.FinalPrice,
            PaymentStatus = booking.PaymentStatus,
            PaymentStatusDisplay = booking.PaymentStatus.ToString(),
            ApprovedByOperatorId = booking.ApprovedByOperatorId,
            ApprovedByOperatorName = booking.ApprovedByOperator?.FullName,
            ApprovedAt = booking.ApprovedAt,
            RejectionReason = booking.RejectionReason,
            NumberOfOccupants = booking.NumberOfOccupants,
            ContactPhone = booking.ContactPhone,
            Notes = booking.Notes,
            CreatedAt = booking.CreatedAt
        };
    }

    public static BookingListItemDto ToBookingListItemDto(Booking booking)
    {
        return new BookingListItemDto
        {
            Id = booking.Id,
            BoatName = booking.Boat?.Name ?? string.Empty,
            BerthNumber = booking.Berth?.BerthNumber ?? string.Empty,
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            Status = booking.Status,
            StatusDisplay = booking.Status.ToString(),
            FinalPrice = booking.FinalPrice,
            CreatedAt = booking.CreatedAt
        };
    }

    public static Booking ToBooking(CreateBookingRequest request, Guid userId, PricingConfiguration pricing)
    {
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
            PaymentStatus = PaymentStatus.Pending
        };

        // Calculate pricing
        CalculateBookingPricing(booking, pricing);

        return booking;
    }

    public static void CalculateBookingPricing(Booking booking, PricingConfiguration pricing)
    {
        var numberOfDays = (int)(booking.EndDate - booking.StartDate).TotalDays;
        if (numberOfDays <= 0) numberOfDays = 1;

        // Base price calculation (using berth's base price per day)
        // This will be set by the service after fetching the berth
        booking.BasePrice = booking.BasePrice;

        // Apply discounts based on duration
        if (booking.DurationInMonths >= 12)
        {
            booking.DiscountPercentage = pricing.TwelveMonthDiscountPercentage;
        }
        else if (booking.DurationInMonths >= 6)
        {
            booking.DiscountPercentage = pricing.SixMonthDiscountPercentage;
        }
        else
        {
            booking.DiscountPercentage = 0;
        }

        booking.DiscountAmount = booking.BasePrice * (booking.DiscountPercentage / 100);
        booking.FinalPrice = booking.BasePrice - booking.DiscountAmount;
    }

    #endregion

    #region ServiceRequest Mappers

    public static ServiceRequestDto ToServiceRequestDto(ServiceRequest request)
    {
        return new ServiceRequestDto
        {
            Id = request.Id,
            UserId = request.UserId,
            UserName = request.User?.FullName ?? string.Empty,
            BoatId = request.BoatId,
            BoatName = request.Boat?.Name ?? string.Empty,
            BookingId = request.BookingId,
            ServiceType = request.ServiceType,
            ServiceTypeDisplay = request.ServiceType.ToString(),
            Status = request.Status,
            StatusDisplay = request.Status.ToString(),
            Description = request.Description,
            RequestedDateTime = request.RequestedDateTime,
            StartedAt = request.StartedAt,
            CompletedAt = request.CompletedAt,
            Price = request.Price,
            PaymentStatus = request.PaymentStatus,
            PaymentStatusDisplay = request.PaymentStatus.ToString(),
            Quantity = request.Quantity,
            Unit = request.Unit,
            Notes = request.Notes,
            OperatorNotes = request.OperatorNotes,
            CreatedAt = request.CreatedAt
        };
    }

    public static ServiceRequestListItemDto ToServiceRequestListItemDto(ServiceRequest request)
    {
        return new ServiceRequestListItemDto
        {
            Id = request.Id,
            BoatName = request.Boat?.Name ?? string.Empty,
            ServiceType = request.ServiceType,
            ServiceTypeDisplay = request.ServiceType.ToString(),
            Status = request.Status,
            StatusDisplay = request.Status.ToString(),
            RequestedDateTime = request.RequestedDateTime,
            Price = request.Price,
            CreatedAt = request.CreatedAt
        };
    }

    public static ServiceRequest ToServiceRequest(CreateServiceRequestRequest createRequest, Guid userId)
    {
        return new ServiceRequest
        {
            UserId = userId,
            BoatId = createRequest.BoatId,
            BookingId = createRequest.BookingId,
            ServiceType = createRequest.ServiceType,
            Description = createRequest.Description,
            RequestedDateTime = createRequest.RequestedDateTime,
            Quantity = createRequest.Quantity,
            Unit = createRequest.Unit,
            Notes = createRequest.Notes,
            Status = ServiceRequestStatus.Pending,
            PaymentStatus = PaymentStatus.Pending
        };
    }

    #endregion

    #region TechnicalRequest Mappers

    public static TechnicalRequestDto ToTechnicalRequestDto(TechnicalRequest request)
    {
        return new TechnicalRequestDto
        {
            Id = request.Id,
            UserId = request.UserId,
            UserName = request.User?.FullName ?? string.Empty,
            BoatId = request.BoatId,
            BoatName = request.Boat?.Name ?? string.Empty,
            BookingId = request.BookingId,
            Title = request.Title,
            Description = request.Description,
            ServiceType = request.ServiceType,
            ServiceTypeDisplay = request.ServiceType.ToString(),
            Status = request.Status,
            StatusDisplay = request.Status.ToString(),
            Priority = request.Priority,
            PriorityDisplay = GetPriorityDisplay(request.Priority),
            RequestedDateTime = request.RequestedDateTime,
            ReviewedByOperatorId = request.ReviewedByOperatorId,
            ReviewedByOperatorName = request.ReviewedByOperator?.FullName,
            ReviewedAt = request.ReviewedAt,
            OperatorRejectionReason = request.OperatorRejectionReason,
            AssignedTeamId = request.AssignedTeamId,
            AssignedTeamName = request.AssignedTeam?.Name,
            AssignedAt = request.AssignedAt,
            AssignedByOperatorId = request.AssignedByOperatorId,
            AssignedByOperatorName = request.AssignedByOperator?.FullName,
            AcceptedAt = request.AcceptedAt,
            WorkStartedAt = request.WorkStartedAt,
            CompletedAt = request.CompletedAt,
            EstimatedHours = request.EstimatedHours,
            ActualHours = request.ActualHours,
            EstimatedCost = request.EstimatedCost,
            FinalCost = request.FinalCost,
            PaymentStatus = request.PaymentStatus,
            PaymentStatusDisplay = request.PaymentStatus.ToString(),
            TeamNotes = request.TeamNotes,
            Notes = request.Notes,
            PartsUsed = request.PartsUsed,
            CreatedAt = request.CreatedAt
        };
    }

    public static TechnicalRequestListItemDto ToTechnicalRequestListItemDto(TechnicalRequest request)
    {
        return new TechnicalRequestListItemDto
        {
            Id = request.Id,
            BoatName = request.Boat?.Name ?? string.Empty,
            Title = request.Title,
            Status = request.Status,
            StatusDisplay = request.Status.ToString(),
            Priority = request.Priority,
            PriorityDisplay = GetPriorityDisplay(request.Priority),
            AssignedTeamName = request.AssignedTeam?.Name,
            RequestedDateTime = request.RequestedDateTime,
            CreatedAt = request.CreatedAt
        };
    }

    public static TechnicalRequest ToTechnicalRequest(CreateTechnicalRequestRequest createRequest, Guid userId)
    {
        return new TechnicalRequest
        {
            UserId = userId,
            BoatId = createRequest.BoatId,
            BookingId = createRequest.BookingId,
            Title = createRequest.Title,
            Description = createRequest.Description,
            ServiceType = createRequest.ServiceType,
            Priority = createRequest.Priority,
            RequestedDateTime = createRequest.RequestedDateTime,
            Notes = createRequest.Notes,
            Status = TechnicalRequestStatus.PendingOperatorReview,
            PaymentStatus = PaymentStatus.Pending
        };
    }

    private static string GetPriorityDisplay(int priority)
    {
        return priority switch
        {
            1 => "Low",
            2 => "Below Normal",
            3 => "Normal",
            4 => "High",
            5 => "Critical",
            _ => "Normal"
        };
    }

    #endregion

    #region TechnicalTeam Mappers

    public static TechnicalTeamDto ToTechnicalTeamDto(TechnicalTeam team, int activeRequestCount = 0)
    {
        return new TechnicalTeamDto
        {
            Id = team.Id,
            Name = team.Name,
            Description = team.Description,
            Availability = team.Availability,
            AvailabilityDisplay = team.Availability.ToString(),
            TeamLeader = team.TeamLeader,
            ContactPhone = team.ContactPhone,
            ContactEmail = team.ContactEmail,
            TeamSize = team.TeamSize,
            Specializations = team.Specializations,
            IsActive = team.IsActive,
            ActiveRequestCount = activeRequestCount,
            CreatedAt = team.CreatedAt
        };
    }

    public static TechnicalTeamListItemDto ToTechnicalTeamListItemDto(TechnicalTeam team, int activeRequestCount = 0)
    {
        return new TechnicalTeamListItemDto
        {
            Id = team.Id,
            Name = team.Name,
            Availability = team.Availability,
            AvailabilityDisplay = team.Availability.ToString(),
            TeamLeader = team.TeamLeader,
            TeamSize = team.TeamSize,
            IsActive = team.IsActive,
            ActiveRequestCount = activeRequestCount
        };
    }

    public static TechnicalTeam ToTechnicalTeam(CreateTechnicalTeamRequest request)
    {
        return new TechnicalTeam
        {
            Name = request.Name,
            Description = request.Description,
            Availability = TechnicalTeamAvailability.Available,
            TeamLeader = request.TeamLeader,
            ContactPhone = request.ContactPhone,
            ContactEmail = request.ContactEmail,
            TeamSize = request.TeamSize,
            Specializations = request.Specializations,
            IsActive = true
        };
    }

    public static void UpdateTechnicalTeam(TechnicalTeam team, UpdateTechnicalTeamRequest request)
    {
        team.Name = request.Name;
        team.Description = request.Description;
        team.Availability = request.Availability;
        team.TeamLeader = request.TeamLeader;
        team.ContactPhone = request.ContactPhone;
        team.ContactEmail = request.ContactEmail;
        team.TeamSize = request.TeamSize;
        team.IsActive = request.IsActive;
        team.Specializations = request.Specializations;
    }

    #endregion

    #region PricingConfiguration Mappers

    public static PricingConfigurationDto ToPricingConfigurationDto(PricingConfiguration config)
    {
        return new PricingConfigurationDto
        {
            Id = config.Id,
            Name = config.Name,
            Description = config.Description,
            SixMonthDiscountPercentage = config.SixMonthDiscountPercentage,
            TwelveMonthDiscountPercentage = config.TwelveMonthDiscountPercentage,
            BasePricePerMeterPerDay = config.BasePricePerMeterPerDay,
            WaterPricePerLiter = config.WaterPricePerLiter,
            WasteDisposalPricePerKg = config.WasteDisposalPricePerKg,
            TechnicalSupportHourlyRate = config.TechnicalSupportHourlyRate,
            FuelPricePerLiter = config.FuelPricePerLiter,
            ElectricityPricePerKwh = config.ElectricityPricePerKwh,
            CleaningBasePrice = config.CleaningBasePrice,
            Currency = config.Currency,
            IsActive = config.IsActive,
            EffectiveFrom = config.EffectiveFrom,
            EffectiveTo = config.EffectiveTo,
            CreatedAt = config.CreatedAt
        };
    }

    public static PricingConfigurationListItemDto ToPricingConfigurationListItemDto(PricingConfiguration config)
    {
        return new PricingConfigurationListItemDto
        {
            Id = config.Id,
            Name = config.Name,
            SixMonthDiscountPercentage = config.SixMonthDiscountPercentage,
            TwelveMonthDiscountPercentage = config.TwelveMonthDiscountPercentage,
            Currency = config.Currency,
            IsActive = config.IsActive,
            EffectiveFrom = config.EffectiveFrom
        };
    }

    public static PricingConfiguration ToPricingConfiguration(CreatePricingConfigurationRequest request)
    {
        return new PricingConfiguration
        {
            Name = request.Name,
            Description = request.Description,
            SixMonthDiscountPercentage = request.SixMonthDiscountPercentage,
            TwelveMonthDiscountPercentage = request.TwelveMonthDiscountPercentage,
            BasePricePerMeterPerDay = request.BasePricePerMeterPerDay,
            WaterPricePerLiter = request.WaterPricePerLiter,
            WasteDisposalPricePerKg = request.WasteDisposalPricePerKg,
            TechnicalSupportHourlyRate = request.TechnicalSupportHourlyRate,
            FuelPricePerLiter = request.FuelPricePerLiter,
            ElectricityPricePerKwh = request.ElectricityPricePerKwh,
            CleaningBasePrice = request.CleaningBasePrice,
            Currency = request.Currency,
            EffectiveFrom = request.EffectiveFrom,
            IsActive = true
        };
    }

    #endregion

    #region Common Helpers

    public static int CalculateTotalPages(int totalCount, int pageSize)
    {
        return (int)Math.Ceiling((double)totalCount / pageSize);
    }

    #endregion
}
