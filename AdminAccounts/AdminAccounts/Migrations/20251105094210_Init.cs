using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 12, 9, 821, DateTimeKind.Unspecified).AddTicks(3581));

            migrationBuilder.UpdateData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 12, 9, 821, DateTimeKind.Unspecified).AddTicks(4074));

            migrationBuilder.UpdateData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 12, 9, 821, DateTimeKind.Unspecified).AddTicks(4078));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 12, 9, 820, DateTimeKind.Unspecified).AddTicks(6868));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 8, 45, 485, DateTimeKind.Unspecified).AddTicks(7687));

            migrationBuilder.UpdateData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 8, 45, 485, DateTimeKind.Unspecified).AddTicks(8039));

            migrationBuilder.UpdateData(
                table: "ProductConditionTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 8, 45, 485, DateTimeKind.Unspecified).AddTicks(8042));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "ModifiedDate",
                value: new DateTime(2025, 11, 5, 15, 8, 45, 485, DateTimeKind.Unspecified).AddTicks(1393));
        }
    }
}
