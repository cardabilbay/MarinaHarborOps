using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MarinaHarborOps.Core.Enums;
using MarinaHarborOps.Core.Models;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Seed configuration for Berth entity.
/// </summary>
public class BerthSeedConfiguration : IEntityTypeConfiguration<Berth>
{
    // Base GUID for berths: 40000000-0000-0000-0000-000000000001 onwards
    private static readonly Guid BaseBerthId = Guid.Parse("40000000-0000-0000-0000-000000000001");

    private static Guid GenerateBerthId(int index)
    {
        var bytes = BaseBerthId.ToByteArray();
        var lastFourBytes = BitConverter.GetBytes(index);
        Array.Copy(lastFourBytes, 0, bytes, 12, 4);
        return new Guid(bytes);
    }

    public void Configure(EntityTypeBuilder<Berth> builder)
    {
        var berths = new List<Berth>();
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var idCounter = 1;

        // Section A - Small berths (up to 10m)
        for (int i = 1; i <= 10; i++)
        {
            berths.Add(new Berth
            {
                Id = GenerateBerthId(idCounter++),
                BerthNumber = $"A-{i:D2}",
                Type = BerthType.Small,
                Status = BerthStatus.Available,
                MaxLengthInMeters = 10m,
                MaxWidthInMeters = 4m,
                MaxDraftInMeters = 2m,
                BasePricePerDay = 50m,
                PricePerMonth = 1200m,
                HasElectricity = true,
                HasWater = true,
                HasFuel = false,
                Section = "A",
                Notes = "Small vessel berths",
                CreatedAt = createdAt
            });
        }

        // Section B - Medium berths (10-20m)
        for (int i = 1; i <= 15; i++)
        {
            berths.Add(new Berth
            {
                Id = GenerateBerthId(idCounter++),
                BerthNumber = $"B-{i:D2}",
                Type = BerthType.Medium,
                Status = i <= 3 ? BerthStatus.Occupied : BerthStatus.Available,
                MaxLengthInMeters = 20m,
                MaxWidthInMeters = 6m,
                MaxDraftInMeters = 3m,
                BasePricePerDay = 100m,
                PricePerMonth = 2500m,
                HasElectricity = true,
                HasWater = true,
                HasFuel = i % 5 == 0,
                Section = "B",
                Notes = "Medium vessel berths",
                CreatedAt = createdAt
            });
        }

        // Section C - Large berths (20-30m)
        for (int i = 1; i <= 10; i++)
        {
            berths.Add(new Berth
            {
                Id = GenerateBerthId(idCounter++),
                BerthNumber = $"C-{i:D2}",
                Type = BerthType.Large,
                Status = i == 1 ? BerthStatus.Maintenance : BerthStatus.Available,
                MaxLengthInMeters = 30m,
                MaxWidthInMeters = 8m,
                MaxDraftInMeters = 4m,
                BasePricePerDay = 200m,
                PricePerMonth = 5000m,
                HasElectricity = true,
                HasWater = true,
                HasFuel = true,
                Section = "C",
                Notes = "Large vessel berths",
                CreatedAt = createdAt
            });
        }

        // Section D - Extra large berths (30m+)
        for (int i = 1; i <= 5; i++)
        {
            berths.Add(new Berth
            {
                Id = GenerateBerthId(idCounter++),
                BerthNumber = $"D-{i:D2}",
                Type = BerthType.ExtraLarge,
                Status = BerthStatus.Available,
                MaxLengthInMeters = 50m,
                MaxWidthInMeters = 12m,
                MaxDraftInMeters = 5m,
                BasePricePerDay = 400m,
                PricePerMonth = 10000m,
                HasElectricity = true,
                HasWater = true,
                HasFuel = true,
                Section = "D",
                Notes = "Extra large vessel berths - superyachts",
                CreatedAt = createdAt
            });
        }

        // Section V - VIP berths
        for (int i = 1; i <= 3; i++)
        {
            berths.Add(new Berth
            {
                Id = GenerateBerthId(idCounter++),
                BerthNumber = $"V-{i:D2}",
                Type = BerthType.VIP,
                Status = BerthStatus.Available,
                MaxLengthInMeters = 40m,
                MaxWidthInMeters = 10m,
                MaxDraftInMeters = 4.5m,
                BasePricePerDay = 600m,
                PricePerMonth = 15000m,
                HasElectricity = true,
                HasWater = true,
                HasFuel = true,
                Section = "V",
                Notes = "VIP berths with premium services",
                CreatedAt = createdAt
            });
        }

        builder.HasData(berths);
    }
}
