using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class PurchaseSalePaymentUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Payments_PaymentId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Payments_PaymentId",
                table: "Sales");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Payments_PaymentId",
                table: "Purchases",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Payments_PaymentId",
                table: "Sales",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Payments_PaymentId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Payments_PaymentId",
                table: "Sales");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Payments_PaymentId",
                table: "Purchases",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Payments_PaymentId",
                table: "Sales",
                column: "PaymentId",
                principalTable: "Payments",
                principalColumn: "Id");
        }
    }
}
