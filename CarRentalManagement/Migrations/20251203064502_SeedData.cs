using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(3937), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(3953), "Black", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(3957), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(3959), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4252), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4253), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4257), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4258), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4378), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4379), "i4", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4382), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4383), "X5", "System" },
                    { 3, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4386), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4387), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4389), new DateTime(2025, 12, 3, 14, 45, 1, 105, DateTimeKind.Local).AddTicks(4390), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
