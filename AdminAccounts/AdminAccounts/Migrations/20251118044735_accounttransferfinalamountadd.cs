using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class accounttransferfinalamountadd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountTransfers_PriceType_PriceTypeId",
                table: "AccountTransfers");

            migrationBuilder.DropIndex(
                name: "IX_AccountTransfers_PriceTypeId",
                table: "AccountTransfers");

            migrationBuilder.DropColumn(
                name: "PriceTypeId",
                table: "AccountTransfers");

            migrationBuilder.AddColumn<decimal>(
                name: "FinalAmount",
                table: "AccountTransfers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinalAmount",
                table: "AccountTransfers");

            migrationBuilder.AddColumn<int>(
                name: "PriceTypeId",
                table: "AccountTransfers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransfers_PriceTypeId",
                table: "AccountTransfers",
                column: "PriceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountTransfers_PriceType_PriceTypeId",
                table: "AccountTransfers",
                column: "PriceTypeId",
                principalTable: "PriceType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
