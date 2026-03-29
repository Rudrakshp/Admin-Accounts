using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminAccounts.Migrations
{
    /// <inheritdoc />
    public partial class PopulateExistingRecordTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Populate Type field for existing Purchase records
            migrationBuilder.Sql(@"
                UPDATE Purchases 
                SET Type = 'Watch' 
                WHERE Type IS NULL OR Type = ''
            ");

            // Populate Type field for existing Sale records
            migrationBuilder.Sql(@"
                UPDATE Sales 
                SET Type = 'Watch' 
                WHERE Type IS NULL OR Type = ''
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert Type field for Purchase records
            migrationBuilder.Sql(@"
                UPDATE Purchases 
                SET Type = NULL 
                WHERE Type = 'Watch'
            ");

            // Revert Type field for Sale records
            migrationBuilder.Sql(@"
                UPDATE Sales 
                SET Type = NULL 
                WHERE Type = 'Watch'
            ");
        }
    }
}
