using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentIdinalltable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Sales",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Purchases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "ProductConditionTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "PriceType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Parties",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Itemes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Incomes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Expenses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "AccountTransfers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Accounts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Sales_DepartmentId",
                table: "Sales",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_DepartmentId",
                table: "Purchases",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductConditionTypes_DepartmentId",
                table: "ProductConditionTypes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceType_DepartmentId",
                table: "PriceType",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_DepartmentId",
                table: "Payments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_DepartmentId",
                table: "Parties",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Itemes_DepartmentId",
                table: "Itemes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_DepartmentId",
                table: "Incomes",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_DepartmentId",
                table: "Expenses",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_DepartmentId",
                table: "Companies",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransfers_DepartmentId",
                table: "AccountTransfers",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_DepartmentId",
                table: "Accounts",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Departments_DepartmentId",
                table: "Accounts",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountTransfers_Departments_DepartmentId",
                table: "AccountTransfers",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_Departments_DepartmentId",
                table: "Companies",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Departments_DepartmentId",
                table: "Expenses",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_Departments_DepartmentId",
                table: "Incomes",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Itemes_Departments_DepartmentId",
                table: "Itemes",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Parties_Departments_DepartmentId",
                table: "Parties",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Departments_DepartmentId",
                table: "Payments",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PriceType_Departments_DepartmentId",
                table: "PriceType",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductConditionTypes_Departments_DepartmentId",
                table: "ProductConditionTypes",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Departments_DepartmentId",
                table: "Purchases",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Departments_DepartmentId",
                table: "Sales",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Departments_DepartmentId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountTransfers_Departments_DepartmentId",
                table: "AccountTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_Companies_Departments_DepartmentId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Departments_DepartmentId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_Departments_DepartmentId",
                table: "Incomes");

            migrationBuilder.DropForeignKey(
                name: "FK_Itemes_Departments_DepartmentId",
                table: "Itemes");

            migrationBuilder.DropForeignKey(
                name: "FK_Parties_Departments_DepartmentId",
                table: "Parties");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Departments_DepartmentId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_PriceType_Departments_DepartmentId",
                table: "PriceType");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductConditionTypes_Departments_DepartmentId",
                table: "ProductConditionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Departments_DepartmentId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Departments_DepartmentId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_DepartmentId",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_DepartmentId",
                table: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_ProductConditionTypes_DepartmentId",
                table: "ProductConditionTypes");

            migrationBuilder.DropIndex(
                name: "IX_PriceType_DepartmentId",
                table: "PriceType");

            migrationBuilder.DropIndex(
                name: "IX_Payments_DepartmentId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Parties_DepartmentId",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_Itemes_DepartmentId",
                table: "Itemes");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_DepartmentId",
                table: "Incomes");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_DepartmentId",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Companies_DepartmentId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_AccountTransfers_DepartmentId",
                table: "AccountTransfers");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_DepartmentId",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "ProductConditionTypes");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "PriceType");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Parties");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Itemes");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "AccountTransfers");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Accounts");
        }
    }
}
