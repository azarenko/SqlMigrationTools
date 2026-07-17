using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SqlMigrationApi.Migrations
{
    /// <inheritdoc />
    public partial class RenameDescriptionToDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Products",
                newName: "Details");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Details",
                table: "Products",
                newName: "Description");
        }
    }
}
