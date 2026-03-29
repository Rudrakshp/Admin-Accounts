using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class RenamePartyMasterToParties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProductConditionTypes",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "Description", "IsActive", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "New product", true, null, new DateTime(2025, 11, 5, 15, 12, 9, 821, DateTimeKind.Unspecified).AddTicks(3581), "Brand New" },
                    { 2, null, new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Almost new", true, null, new DateTime(2025, 11, 5, 15, 12, 9, 821, DateTimeKind.Unspecified).AddTicks(4074), "Like New" },
                    { 3, null, new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Used product", true, null, new DateTime(2025, 11, 5, 15, 12, 9, 821, DateTimeKind.Unspecified).AddTicks(4078), "Used" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "Email", "FullName", "IsActive", "ModifiedBy", "ModifiedDate", "Password", "Role", "Username" },
                values: new object[] { 1, null, new DateTime(2024, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@system.com", "System Administrator", true, null, new DateTime(2025, 11, 5, 15, 12, 9, 820, DateTimeKind.Unspecified).AddTicks(6868), "admin123", "Admin", "admin" });
        }
    }
}
