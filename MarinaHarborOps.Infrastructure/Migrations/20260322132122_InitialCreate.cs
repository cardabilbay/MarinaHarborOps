using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MarinaHarborOps.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Berths",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BerthNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Medium"),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Available"),
                    MaxLengthInMeters = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    MaxWidthInMeters = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    MaxDraftInMeters = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    BasePricePerDay = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    PricePerMonth = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    HasElectricity = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasWater = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasFuel = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Section = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Berths", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PricingConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    SixMonthDiscountPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false, defaultValue: 10m),
                    TwelveMonthDiscountPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false, defaultValue: 20m),
                    BasePricePerMeterPerDay = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    WaterPricePerLiter = table.Column<decimal>(type: "TEXT", precision: 18, scale: 4, nullable: false),
                    WasteDisposalPricePerKg = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    TechnicalSupportHourlyRate = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    FuelPricePerLiter = table.Column<decimal>(type: "TEXT", precision: 18, scale: 3, nullable: false),
                    ElectricityPricePerKwh = table.Column<decimal>(type: "TEXT", precision: 18, scale: 4, nullable: false),
                    CleaningBasePrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false, defaultValue: "USD"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EffectiveTo = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    IsSystemRole = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalTeams",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Availability = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Available"),
                    TeamLeader = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ContactPhone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    ContactEmail = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    TeamSize = table.Column<int>(type: "INTEGER", nullable: false),
                    Specializations = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalTeams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EmergencyPhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ProfilePictureUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CompanyName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    TaxId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Boats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Other"),
                    LengthInMeters = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    WidthInMeters = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    DraftInMeters = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    WeightInTonnes = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    YearBuilt = table.Column<int>(type: "INTEGER", nullable: true),
                    Manufacturer = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Model = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    EngineType = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    OwnerId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Boats_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TokenHash = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    JwtId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsRevoked = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    RevokedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RevocationReason = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastUsedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedByIp = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    LastUsedByIp = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true),
                    UserAgent = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BoatId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BerthId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DurationInMonths = table.Column<int>(type: "INTEGER", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    BasePrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DiscountPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    FinalPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    PaymentStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    ApprovedByOperatorId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    RejectionReason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    NumberOfOccupants = table.Column<int>(type: "INTEGER", nullable: true),
                    ContactPhone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Berths_BerthId",
                        column: x => x.BerthId,
                        principalTable: "Berths",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Boats_BoatId",
                        column: x => x.BoatId,
                        principalTable: "Boats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_ApprovedByOperatorId",
                        column: x => x.ApprovedByOperatorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BoatId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BookingId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ServiceType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    RequestedDateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    PaymentStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    Quantity = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    Unit = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    OperatorNotes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Boats_BoatId",
                        column: x => x.BoatId,
                        principalTable: "Boats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BoatId = table.Column<Guid>(type: "TEXT", nullable: false),
                    BookingId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    ServiceType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "TechnicalSupport"),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "PendingOperatorReview"),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 3),
                    RequestedDateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReviewedByOperatorId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    OperatorRejectionReason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    AssignedTeamId = table.Column<Guid>(type: "TEXT", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AssignedByOperatorId = table.Column<Guid>(type: "TEXT", nullable: true),
                    AcceptedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    WorkStartedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EstimatedHours = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    ActualHours = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    EstimatedCost = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    FinalCost = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    PaymentStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    TeamNotes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    PartsUsed = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicalRequests_Boats_BoatId",
                        column: x => x.BoatId,
                        principalTable: "Boats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalRequests_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TechnicalRequests_TechnicalTeams_AssignedTeamId",
                        column: x => x.AssignedTeamId,
                        principalTable: "TechnicalTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TechnicalRequests_Users_AssignedByOperatorId",
                        column: x => x.AssignedByOperatorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TechnicalRequests_Users_ReviewedByOperatorId",
                        column: x => x.ReviewedByOperatorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TechnicalRequests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Berths",
                columns: new[] { "Id", "BasePricePerDay", "BerthNumber", "CreatedAt", "HasElectricity", "HasFuel", "HasWater", "MaxDraftInMeters", "MaxLengthInMeters", "MaxWidthInMeters", "Notes", "PricePerMonth", "Section", "Status", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000001000000"), 50m, "A-01", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000002000000"), 50m, "A-02", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000003000000"), 50m, "A-03", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000004000000"), 50m, "A-04", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000005000000"), 50m, "A-05", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000006000000"), 50m, "A-06", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000007000000"), 50m, "A-07", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000008000000"), 50m, "A-08", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-000009000000"), 50m, "A-09", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-00000a000000"), 50m, "A-10", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 2m, 10m, 4m, "Small vessel berths", 1200m, "A", "Available", "Small", null },
                    { new Guid("40000000-0000-0000-0000-00000b000000"), 100m, "B-01", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Occupied", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-00000c000000"), 100m, "B-02", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Occupied", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-00000d000000"), 100m, "B-03", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Occupied", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-00000e000000"), 100m, "B-04", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-00000f000000"), 100m, "B-05", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000010000000"), 100m, "B-06", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000011000000"), 100m, "B-07", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000012000000"), 100m, "B-08", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000013000000"), 100m, "B-09", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000014000000"), 100m, "B-10", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000015000000"), 100m, "B-11", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000016000000"), 100m, "B-12", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000017000000"), 100m, "B-13", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000018000000"), 100m, "B-14", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, false, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-000019000000"), 100m, "B-15", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 3m, 20m, 6m, "Medium vessel berths", 2500m, "B", "Available", "Medium", null },
                    { new Guid("40000000-0000-0000-0000-00001a000000"), 200m, "C-01", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Maintenance", "Large", null },
                    { new Guid("40000000-0000-0000-0000-00001b000000"), 200m, "C-02", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-00001c000000"), 200m, "C-03", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-00001d000000"), 200m, "C-04", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-00001e000000"), 200m, "C-05", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-00001f000000"), 200m, "C-06", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-000020000000"), 200m, "C-07", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-000021000000"), 200m, "C-08", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-000022000000"), 200m, "C-09", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-000023000000"), 200m, "C-10", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4m, 30m, 8m, "Large vessel berths", 5000m, "C", "Available", "Large", null },
                    { new Guid("40000000-0000-0000-0000-000024000000"), 400m, "D-01", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 5m, 50m, 12m, "Extra large vessel berths - superyachts", 10000m, "D", "Available", "ExtraLarge", null },
                    { new Guid("40000000-0000-0000-0000-000025000000"), 400m, "D-02", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 5m, 50m, 12m, "Extra large vessel berths - superyachts", 10000m, "D", "Available", "ExtraLarge", null },
                    { new Guid("40000000-0000-0000-0000-000026000000"), 400m, "D-03", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 5m, 50m, 12m, "Extra large vessel berths - superyachts", 10000m, "D", "Available", "ExtraLarge", null },
                    { new Guid("40000000-0000-0000-0000-000027000000"), 400m, "D-04", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 5m, 50m, 12m, "Extra large vessel berths - superyachts", 10000m, "D", "Available", "ExtraLarge", null },
                    { new Guid("40000000-0000-0000-0000-000028000000"), 400m, "D-05", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 5m, 50m, 12m, "Extra large vessel berths - superyachts", 10000m, "D", "Available", "ExtraLarge", null },
                    { new Guid("40000000-0000-0000-0000-000029000000"), 600m, "V-01", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4.5m, 40m, 10m, "VIP berths with premium services", 15000m, "V", "Available", "VIP", null },
                    { new Guid("40000000-0000-0000-0000-00002a000000"), 600m, "V-02", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4.5m, 40m, 10m, "VIP berths with premium services", 15000m, "V", "Available", "VIP", null },
                    { new Guid("40000000-0000-0000-0000-00002b000000"), 600m, "V-03", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, true, true, 4.5m, 40m, 10m, "VIP berths with premium services", 15000m, "V", "Available", "VIP", null }
                });

            migrationBuilder.InsertData(
                table: "PricingConfigurations",
                columns: new[] { "Id", "BasePricePerMeterPerDay", "CleaningBasePrice", "CreatedAt", "Currency", "Description", "EffectiveFrom", "EffectiveTo", "ElectricityPricePerKwh", "FuelPricePerLiter", "IsActive", "Name", "SixMonthDiscountPercentage", "TechnicalSupportHourlyRate", "TwelveMonthDiscountPercentage", "UpdatedAt", "WasteDisposalPricePerKg", "WaterPricePerLiter" },
                values: new object[] { new Guid("50000000-0000-0000-0000-000000000001"), 5.00m, 150.00m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "USD", "Default pricing configuration for the marina", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 0.15m, 1.25m, true, "Standard Pricing 2024", 10m, 85.00m, 20m, null, 0.50m, 0.005m });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "Description", "IsSystemRole", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System administrator with full access", true, "Admin", "ADMIN", null },
                    { new Guid("00000000-0000-0000-0000-000000000002"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Marina operator who approves bookings and technical requests", true, "Operator", "OPERATOR", null },
                    { new Guid("00000000-0000-0000-0000-000000000003"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Boat or yacht owner who can request services and bookings", true, "Owner", "OWNER", null },
                    { new Guid("00000000-0000-0000-0000-000000000004"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Technical team member who handles technical support requests", true, "TechnicalTeam", "TECHNICALTEAM", null }
                });

            migrationBuilder.InsertData(
                table: "TechnicalTeams",
                columns: new[] { "Id", "Availability", "ContactEmail", "ContactPhone", "CreatedAt", "Description", "IsActive", "Name", "Specializations", "TeamLeader", "TeamSize", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), "Available", "engine.team@marinaharbor.com", "+1-555-0301", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Expert team for engine maintenance and repair", true, "Engine Specialists", "Engine Repair,Engine Maintenance,Fuel Systems,Propulsion Systems", "James Taylor", 4, null },
                    { new Guid("30000000-0000-0000-0000-000000000002"), "Available", "electrical.team@marinaharbor.com", "+1-555-0302", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Specialized in marine electrical systems and electronics", true, "Electrical Systems Team", "Electrical Systems,Navigation Equipment,Communication Systems,Battery Systems", "Lisa Anderson", 3, null },
                    { new Guid("30000000-0000-0000-0000-000000000003"), "Available", "hull.team@marinaharbor.com", "+1-555-0303", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Expert team for hull repairs and structural maintenance", true, "Hull & Structural Team", "Hull Repair,Fiberglass Work,Painting,Structural Repairs", "Mark Thompson", 5, null },
                    { new Guid("30000000-0000-0000-0000-000000000004"), "Busy", "plumbing.team@marinaharbor.com", "+1-555-0304", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Specialized in marine plumbing and water systems", true, "Plumbing & Water Systems", "Plumbing,Water Systems,Waste Systems,Bilge Pumps", "Nancy White", 2, null },
                    { new Guid("30000000-0000-0000-0000-000000000005"), "Available", "rigging.team@marinaharbor.com", "+1-555-0305", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Expert team for sailboat rigging and sail maintenance", true, "Rigging & Sails Team", "Rigging,Sail Repair,Mast Work,Winches", "Peter Martin", 3, null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "Address", "City", "CompanyName", "ConcurrencyStamp", "Country", "CreatedAt", "Email", "EmailConfirmed", "EmergencyPhoneNumber", "FirstName", "IsActive", "LastLoginAt", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "Notes", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "PostalCode", "ProfilePictureUrl", "SecurityStamp", "TaxId", "TwoFactorEnabled", "UpdatedAt", "UserName" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), 0, null, null, null, "77c47d6d-c193-4cda-bebf-b83c8d3b7cfb", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@marinaharbor.com", true, null, "System", true, null, "Administrator", false, null, "ADMIN@MARINAHARBOR.COM", "ADMIN@MARINAHARBOR.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0100", true, null, null, null, null, false, null, "admin@marinaharbor.com" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), 0, null, null, null, "8d7d2d28-a107-4d56-acbb-a9176b5ed5c7", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "operator1@marinaharbor.com", true, null, "John", true, null, "Smith", false, null, "OPERATOR1@MARINAHARBOR.COM", "OPERATOR1@MARINAHARBOR.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0101", true, null, null, null, null, false, null, "operator1@marinaharbor.com" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), 0, null, null, null, "5accf0f9-b846-4a83-a1c5-b930b8495789", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "operator2@marinaharbor.com", true, null, "Sarah", true, null, "Johnson", false, null, "OPERATOR2@MARINAHARBOR.COM", "OPERATOR2@MARINAHARBOR.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0102", true, null, null, null, null, false, null, "operator2@marinaharbor.com" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), 0, null, null, null, "b44393dc-1271-48a6-8114-f29019396b24", null, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "owner1@example.com", true, null, "Michael", true, null, "Williams", false, null, "OWNER1@EXAMPLE.COM", "OWNER1@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0201", true, null, null, null, null, false, null, "owner1@example.com" },
                    { new Guid("10000000-0000-0000-0000-000000000005"), 0, null, null, null, "966ac890-c5e4-4268-830f-8eb570a39fe0", null, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "owner2@example.com", true, null, "Emily", true, null, "Brown", false, null, "OWNER2@EXAMPLE.COM", "OWNER2@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0202", true, null, null, null, null, false, null, "owner2@example.com" },
                    { new Guid("10000000-0000-0000-0000-000000000006"), 0, null, null, null, "48f16431-b23a-4c1a-a7ed-3058c34567cc", null, new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), "owner3@example.com", true, null, "David", true, null, "Miller", false, null, "OWNER3@EXAMPLE.COM", "OWNER3@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0203", true, null, null, null, null, false, null, "owner3@example.com" },
                    { new Guid("10000000-0000-0000-0000-000000000007"), 0, null, null, null, "b753d42b-9ee5-4ac8-919c-72bef73435c2", null, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), "owner4@example.com", true, null, "Jennifer", true, null, "Davis", false, null, "OWNER4@EXAMPLE.COM", "OWNER4@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0204", true, null, null, null, null, false, null, "owner4@example.com" },
                    { new Guid("10000000-0000-0000-0000-000000000008"), 0, null, null, null, "9f317411-45a7-4e27-8932-bcf7d363a31d", null, new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), "owner5@example.com", true, null, "Robert", true, null, "Wilson", false, null, "OWNER5@EXAMPLE.COM", "OWNER5@EXAMPLE.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0205", true, null, null, null, null, false, null, "owner5@example.com" },
                    { new Guid("10000000-0000-0000-0000-000000000009"), 0, null, null, null, "65959ed8-a4fc-4e7c-a34b-7b0258a9e702", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tech1@marinaharbor.com", true, null, "James", true, null, "Taylor", false, null, "TECH1@MARINAHARBOR.COM", "TECH1@MARINAHARBOR.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0301", true, null, null, null, null, false, null, "tech1@marinaharbor.com" },
                    { new Guid("10000000-0000-0000-0000-000000000010"), 0, null, null, null, "718bea8c-d940-40b0-a6d6-b8e984a76f8d", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tech2@marinaharbor.com", true, null, "Lisa", true, null, "Anderson", false, null, "TECH2@MARINAHARBOR.COM", "TECH2@MARINAHARBOR.COM", null, "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==", "+1-555-0302", true, null, null, null, null, false, null, "tech2@marinaharbor.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000003") },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000004") },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000005") },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000006") },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000007") },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000008") },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000009") },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000010") }
                });

            migrationBuilder.InsertData(
                table: "Boats",
                columns: new[] { "Id", "CreatedAt", "DraftInMeters", "EngineType", "LengthInMeters", "Manufacturer", "Model", "Name", "OwnerId", "RegistrationNumber", "Type", "UpdatedAt", "WeightInTonnes", "WidthInMeters", "YearBuilt" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), 2.1m, null, 12.5m, "Beneteau", "Oceanis 41.1", "Sea Breeze", new Guid("10000000-0000-0000-0000-000000000004"), "US-12345-AB", "Sailboat", null, 8.5m, 4.2m, 2018 },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2.8m, "Twin Volvo Penta IPS600", 18.0m, "Sunseeker", "Manhattan 55", "Lady Luck", new Guid("10000000-0000-0000-0000-000000000005"), "US-23456-CD", "Yacht", null, 25.0m, 5.5m, 2020 },
                    { new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), 1.2m, "Twin Mercury 300HP", 8.5m, "Boston Whaler", "280 Outrage", "Wave Runner", new Guid("10000000-0000-0000-0000-000000000006"), "US-34567-EF", "Motorboat", null, 3.5m, 3.0m, 2019 },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1.4m, null, 14.0m, "Lagoon", "46", "Island Dream", new Guid("10000000-0000-0000-0000-000000000007"), "US-45678-GH", "Catamaran", null, 12.0m, 7.5m, 2021 },
                    { new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), 3.5m, "Twin MTU 16V 2000 M96L", 28.0m, "Azimut", "Grande 27 Metri", "Poseidon's Pride", new Guid("10000000-0000-0000-0000-000000000008"), "US-56789-IJ", "Yacht", null, 65.0m, 7.0m, 2017 },
                    { new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1.0m, "Yamaha F300", 7.0m, "Grady-White", "251 Coastal Explorer", "Little Fish", new Guid("10000000-0000-0000-0000-000000000004"), "US-67890-KL", "FishingBoat", null, 2.5m, 2.8m, 2015 },
                    { new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 4, 15, 0, 0, 0, 0, DateTimeKind.Utc), 0.5m, null, 3.5m, "Sea-Doo", "RXP-X 300", "Speed Demon", new Guid("10000000-0000-0000-0000-000000000005"), "US-78901-MN", "JetSki", null, 0.5m, 1.2m, 2023 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Berths_BerthNumber",
                table: "Berths",
                column: "BerthNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Berths_Section",
                table: "Berths",
                column: "Section");

            migrationBuilder.CreateIndex(
                name: "IX_Berths_Status",
                table: "Berths",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Berths_Type",
                table: "Berths",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Boats_CreatedAt",
                table: "Boats",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Boats_OwnerId",
                table: "Boats",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Boats_RegistrationNumber",
                table: "Boats",
                column: "RegistrationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Boats_Type",
                table: "Boats",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ApprovedByOperatorId",
                table: "Bookings",
                column: "ApprovedByOperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BerthId",
                table: "Bookings",
                column: "BerthId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BerthId_StartDate_EndDate",
                table: "Bookings",
                columns: new[] { "BerthId", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BoatId",
                table: "Bookings",
                column: "BoatId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EndDate",
                table: "Bookings",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_PaymentStatus",
                table: "Bookings",
                column: "PaymentStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_StartDate",
                table: "Bookings",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status",
                table: "Bookings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingConfigurations_EffectiveFrom",
                table: "PricingConfigurations",
                column: "EffectiveFrom");

            migrationBuilder.CreateIndex(
                name: "IX_PricingConfigurations_IsActive",
                table: "PricingConfigurations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PricingConfigurations_IsActive_EffectiveFrom",
                table: "PricingConfigurations",
                columns: new[] { "IsActive", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_PricingConfigurations_Name",
                table: "PricingConfigurations",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_ExpiresAt",
                table: "RefreshTokens",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_IsRevoked",
                table: "RefreshTokens",
                column: "IsRevoked");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_JwtId",
                table: "RefreshTokens",
                column: "JwtId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId_IsRevoked",
                table: "RefreshTokens",
                columns: new[] { "UserId", "IsRevoked" });

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_BoatId",
                table: "ServiceRequests",
                column: "BoatId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_BookingId",
                table: "ServiceRequests",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_CreatedAt",
                table: "ServiceRequests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_PaymentStatus",
                table: "ServiceRequests",
                column: "PaymentStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_ServiceType",
                table: "ServiceRequests",
                column: "ServiceType");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_Status",
                table: "ServiceRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_UserId",
                table: "ServiceRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_AssignedByOperatorId",
                table: "TechnicalRequests",
                column: "AssignedByOperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_AssignedTeamId",
                table: "TechnicalRequests",
                column: "AssignedTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_BoatId",
                table: "TechnicalRequests",
                column: "BoatId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_BookingId",
                table: "TechnicalRequests",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_CreatedAt",
                table: "TechnicalRequests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_PaymentStatus",
                table: "TechnicalRequests",
                column: "PaymentStatus");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_Priority",
                table: "TechnicalRequests",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_ReviewedByOperatorId",
                table: "TechnicalRequests",
                column: "ReviewedByOperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_Status",
                table: "TechnicalRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalRequests_UserId",
                table: "TechnicalRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalTeams_Availability",
                table: "TechnicalTeams",
                column: "Availability");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalTeams_IsActive",
                table: "TechnicalTeams",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalTeams_Name",
                table: "TechnicalTeams",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedAt",
                table: "Users",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsActive",
                table: "Users",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "PricingConfigurations");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "ServiceRequests");

            migrationBuilder.DropTable(
                name: "TechnicalRequests");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "TechnicalTeams");

            migrationBuilder.DropTable(
                name: "Berths");

            migrationBuilder.DropTable(
                name: "Boats");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
