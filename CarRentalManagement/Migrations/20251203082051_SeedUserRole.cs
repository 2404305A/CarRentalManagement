using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "0d5ac688-3084-4089-bb3a-e7e0fa87bafd", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEPjAyrGqY/IswuVhWCJfeRjUNgy/aIB7MvcuSIg6V31lbRG/2SjWPYYRkQkFYV6btg==", null, false, "a16d0983-ef24-4fa1-969c-55522d45342a", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8264), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8274) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8276), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8277) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8463), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8463) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8465), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8466) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8545), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8546) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8548), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8549) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8550), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8551) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8552), new DateTime(2025, 12, 3, 16, 20, 50, 549, DateTimeKind.Local).AddTicks(8553) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2712), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2724) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2727), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2728) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2987), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2988) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2990), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(2991) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3095), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3096) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3098), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3099) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3100), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3101) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3103), new DateTime(2025, 12, 3, 15, 35, 53, 419, DateTimeKind.Local).AddTicks(3104) });
        }
    }
}
