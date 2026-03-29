using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class MakePriceTypeNullableInPurchase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_PriceType_PriceTypeId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_PriceType_PriceTypeId",
                table: "Purchases");

            migrationBuilder.AlterColumn<int>(
                name: "PriceTypeId",
                table: "Purchases",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_PriceType_PriceTypeId",
                table: "Accounts",
                column: "PriceTypeId",
                principalTable: "PriceType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_PriceType_PriceTypeId",
                table: "Purchases",
                column: "PriceTypeId",
                principalTable: "PriceType",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_PriceType_PriceTypeId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_PriceType_PriceTypeId",
                table: "Purchases");

            migrationBuilder.AlterColumn<int>(
                name: "PriceTypeId",
                table: "Purchases",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_PriceType_PriceTypeId",
                table: "Accounts",
                column: "PriceTypeId",
                principalTable: "PriceType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_PriceType_PriceTypeId",
                table: "Purchases",
                column: "PriceTypeId",
                principalTable: "PriceType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
