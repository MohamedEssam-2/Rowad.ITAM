using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rowad.ITAM.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexForActiveAssetAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AssetAssignments_AssetId",
                table: "AssetAssignments");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAssignments_AssetId",
                table: "AssetAssignments",
                column: "AssetId",
                unique: true,
                filter: "[ReturnedAt] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AssetAssignments_AssetId",
                table: "AssetAssignments");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAssignments_AssetId",
                table: "AssetAssignments",
                column: "AssetId");
        }
    }
}
