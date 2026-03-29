using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class SyncAllChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "SaleItems");

            migrationBuilder.DropColumn(
                name: "PriceType",
                table: "SaleItems");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "PurchaseItems");

            migrationBuilder.DropColumn(
                name: "PriceType",
                table: "PurchaseItems");

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "Sales",
                type: "decimal(18,6)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PriceTypeId",
                table: "Sales",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "Purchases",
                type: "decimal(18,6)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PriceTypeId",
                table: "Purchases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PriceTypeMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PriceType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceTypeMaster", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sales_PriceTypeId",
                table: "Sales",
                column: "PriceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_PriceTypeId",
                table: "Purchases",
                column: "PriceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_PriceTypeMaster_PriceTypeId",
                table: "Purchases",
                column: "PriceTypeId",
                principalTable: "PriceTypeMaster",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_PriceTypeMaster_PriceTypeId",
                table: "Sales",
                column: "PriceTypeId",
                principalTable: "PriceTypeMaster",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_PriceTypeMaster_PriceTypeId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_PriceTypeMaster_PriceTypeId",
                table: "Sales");

            migrationBuilder.DropTable(
                name: "PriceTypeMaster");

            migrationBuilder.DropIndex(
                name: "IX_Sales_PriceTypeId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_PriceTypeId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "PriceTypeId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "PriceTypeId",
                table: "Purchases");

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "SaleItems",
                type: "decimal(18,6)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PriceType",
                table: "SaleItems",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                table: "PurchaseItems",
                type: "decimal(18,6)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PriceType",
                table: "PurchaseItems",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }
    }
}
