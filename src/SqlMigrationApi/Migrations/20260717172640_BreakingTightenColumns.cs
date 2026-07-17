using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SqlMigrationApi.Migrations
{
    /// <inheritdoc />
    public partial class BreakingTightenColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // BREAKING #1: impossible data conversion (NULL -> NOT NULL).
            // Products.UpdatedAt contains NULL rows, so making it required aborts with:
            //   Cannot insert the value NULL into column 'UpdatedAt' ...
            //   / column does not allow nulls. ALTER TABLE failed.
            migrationBuilder.Sql("ALTER TABLE [Products] ALTER COLUMN [UpdatedAt] datetime2 NOT NULL;");

            // BREAKING #2: impossible data conversion (length truncation).
            // Products.Details holds text longer than 10 chars, so shrinking the column aborts with:
            //   String or binary data would be truncated in table 'SqlMigrationApi.dbo.Products', column 'Details'.
            migrationBuilder.Sql("ALTER TABLE [Products] ALTER COLUMN [Details] nvarchar(10) NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE [Products] ALTER COLUMN [Details] nvarchar(max) NULL;");
            migrationBuilder.Sql("ALTER TABLE [Products] ALTER COLUMN [UpdatedAt] datetime2 NULL;");
        }
    }
}
