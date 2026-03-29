using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class menu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Parent_Menu_ID = table.Column<int>(type: "int", nullable: true),
                    Order_No = table.Column<int>(type: "int", nullable: false),
                    Menu_Key = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Menu_Name = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Menu_Type = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Area = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Controller = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Action = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Route = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Is_Only_For_Admin = table.Column<bool>(type: "bit", nullable: false),
                    Is_Only_For_Super_Admin = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Menus");
        }
    }
}
