using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for Boat entity.
/// </summary>
public class BoatSeedConfiguration : IEntityTypeConfiguration<Boat>
{
    // Pre-defined GUIDs for boats
    public static readonly Guid Boat1Id = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid Boat2Id = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public static readonly Guid Boat3Id = Guid.Parse("20000000-0000-0000-0000-000000000003");
    public static readonly Guid Boat4Id = Guid.Parse("20000000-0000-0000-0000-000000000004");
    public static readonly Guid Boat5Id = Guid.Parse("20000000-0000-0000-0000-000000000005");
    public static readonly Guid Boat6Id = Guid.Parse("20000000-0000-0000-0000-000000000006");
    public static readonly Guid Boat7Id = Guid.Parse("20000000-0000-0000-0000-000000000007");

    public void Configure(EntityTypeBuilder<Boat> builder)
    {
        builder.HasData(
            // Boats for owner1 (Michael Williams)
            new Boat
            {
                Id = Boat1Id,
                Name = "Sea Breeze",
                RegistrationNumber = "US-12345-AB",
                Type = BoatType.Sailboat,
                LengthInMeters = 12.5m,
                WidthInMeters = 4.2m,
                DraftInMeters = 2.1m,
                WeightInTonnes = 8.5m,
                YearBuilt = 2018,
                Manufacturer = "Beneteau",
                Model = "Oceanis 41.1",
                OwnerId = AppUserSeedConfiguration.Owner1UserId,
                CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },

            // Boat for owner2 (Emily Brown)
            new Boat
            {
                Id = Boat2Id,
                Name = "Lady Luck",
                RegistrationNumber = "US-23456-CD",
                Type = BoatType.Yacht,
                LengthInMeters = 18.0m,
                WidthInMeters = 5.5m,
                DraftInMeters = 2.8m,
                WeightInTonnes = 25.0m,
                YearBuilt = 2020,
                Manufacturer = "Sunseeker",
                Model = "Manhattan 55",
                EngineType = "Twin Volvo Penta IPS600",
                OwnerId = AppUserSeedConfiguration.Owner2UserId,
                CreatedAt = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            // Boat for owner3 (David Miller)
            new Boat
            {
                Id = Boat3Id,
                Name = "Wave Runner",
                RegistrationNumber = "US-34567-EF",
                Type = BoatType.Motorboat,
                LengthInMeters = 8.5m,
                WidthInMeters = 3.0m,
                DraftInMeters = 1.2m,
                WeightInTonnes = 3.5m,
                YearBuilt = 2019,
                Manufacturer = "Boston Whaler",
                Model = "280 Outrage",
                EngineType = "Twin Mercury 300HP",
                OwnerId = AppUserSeedConfiguration.Owner3UserId,
                CreatedAt = new DateTime(2024, 2, 15, 0, 0, 0, DateTimeKind.Utc)
            },

            // Boat for owner4 (Jennifer Davis)
            new Boat
            {
                Id = Boat4Id,
                Name = "Island Dream",
                RegistrationNumber = "US-45678-GH",
                Type = BoatType.Catamaran,
                LengthInMeters = 14.0m,
                WidthInMeters = 7.5m,
                DraftInMeters = 1.4m,
                WeightInTonnes = 12.0m,
                YearBuilt = 2021,
                Manufacturer = "Lagoon",
                Model = "46",
                OwnerId = AppUserSeedConfiguration.Owner4UserId,
                CreatedAt = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            // Boat for owner5 (Robert Wilson)
            new Boat
            {
                Id = Boat5Id,
                Name = "Poseidon's Pride",
                RegistrationNumber = "US-56789-IJ",
                Type = BoatType.Yacht,
                LengthInMeters = 28.0m,
                WidthInMeters = 7.0m,
                DraftInMeters = 3.5m,
                WeightInTonnes = 65.0m,
                YearBuilt = 2017,
                Manufacturer = "Azimut",
                Model = "Grande 27 Metri",
                EngineType = "Twin MTU 16V 2000 M96L",
                OwnerId = AppUserSeedConfiguration.Owner5UserId,
                CreatedAt = new DateTime(2024, 3, 15, 0, 0, 0, DateTimeKind.Utc)
            },

            // Additional boat for owner1
            new Boat
            {
                Id = Boat6Id,
                Name = "Little Fish",
                RegistrationNumber = "US-67890-KL",
                Type = BoatType.FishingBoat,
                LengthInMeters = 7.0m,
                WidthInMeters = 2.8m,
                DraftInMeters = 1.0m,
                WeightInTonnes = 2.5m,
                YearBuilt = 2015,
                Manufacturer = "Grady-White",
                Model = "251 Coastal Explorer",
                EngineType = "Yamaha F300",
                OwnerId = AppUserSeedConfiguration.Owner1UserId,
                CreatedAt = new DateTime(2024, 4, 1, 0, 0, 0, DateTimeKind.Utc)
            },

            // Additional boat for owner2
            new Boat
            {
                Id = Boat7Id,
                Name = "Speed Demon",
                RegistrationNumber = "US-78901-MN",
                Type = BoatType.JetSki,
                LengthInMeters = 3.5m,
                WidthInMeters = 1.2m,
                DraftInMeters = 0.5m,
                WeightInTonnes = 0.5m,
                YearBuilt = 2023,
                Manufacturer = "Sea-Doo",
                Model = "RXP-X 300",
                OwnerId = AppUserSeedConfiguration.Owner2UserId,
                CreatedAt = new DateTime(2024, 4, 15, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
