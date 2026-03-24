using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarinaHarborOps.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAllEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "cdead3ed-c300-4742-8bf4-fd134d2eb4c2", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "31b29373-8ca9-41a0-a8f5-51d305ee94b4", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "d15217e1-1113-46b8-8f83-47b2453bd32f", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "fc35887a-e3ce-4498-abfa-56c647e00025", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "9375aa6a-d34a-4606-94b9-05b14d089f04", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "7c6e0080-1c65-48c6-8f73-e201f2367ed1", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000007"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "8e7efc23-21d8-4aa1-939d-34d7f7308399", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000008"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "019bfee0-ea16-46fb-9202-db49948f4ad2", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000009"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "536539e5-34aa-4405-b323-edc58db6ba6d", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000010"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "68797568-626d-4d0e-a67f-b579743623ad", "AQAAAAEAACcQAAAAEH7W7A8HLDZIwKmBgf+ef6oHNUE6Dw4wEc60r+CRoTDua6ohvBlu4OQVTGH0tIA+wQ==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "77c47d6d-c193-4cda-bebf-b83c8d3b7cfb", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "8d7d2d28-a107-4d56-acbb-a9176b5ed5c7", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "5accf0f9-b846-4a83-a1c5-b930b8495789", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "b44393dc-1271-48a6-8114-f29019396b24", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000005"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "966ac890-c5e4-4268-830f-8eb570a39fe0", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000006"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "48f16431-b23a-4c1a-a7ed-3058c34567cc", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000007"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "b753d42b-9ee5-4ac8-919c-72bef73435c2", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000008"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "9f317411-45a7-4e27-8932-bcf7d363a31d", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000009"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "65959ed8-a4fc-4e7c-a34b-7b0258a9e702", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000010"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "718bea8c-d940-40b0-a6d6-b8e984a76f8d", "AQAAAAIAAYagAAAAEGjGhJ9hJHhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhJhA==" });
        }
    }
}
