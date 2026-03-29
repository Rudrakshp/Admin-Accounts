using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceTypeToAccountMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PriceTypeId",
                table: "Accounts",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_PriceTypeId",
                table: "Accounts",
                column: "PriceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_PriceType_PriceTypeId",
                table: "Accounts",
                column: "PriceTypeId",
                principalTable: "PriceType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_PriceType_PriceTypeId",
                table: "Accounts");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_PriceTypeId",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "PriceTypeId",
                table: "Accounts");
        }
    }
}
