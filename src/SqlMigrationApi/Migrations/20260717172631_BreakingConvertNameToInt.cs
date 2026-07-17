using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SqlMigrationApi.Migrations
{
    /// <inheritdoc />
    public partial class BreakingConvertNameToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // BREAKING: impossible type conversion.
            // Products.Name is nvarchar and holds non-numeric text (e.g. 'Wireless Keyboard').
            // SQL Server cannot convert these to int and aborts with:
            //   Conversion failed when converting the nvarchar value 'Wireless Keyboard' to data type int.
            // (The dependent index is dropped first so the conversion itself is what fails.)
            migrationBuilder.Sql("DROP INDEX [IX_Products_Name] ON [Products];");
            migrationBuilder.Sql("ALTER TABLE [Products] ALTER COLUMN [Name] int NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE [Products] ALTER COLUMN [Name] nvarchar(200) NOT NULL;");
            migrationBuilder.Sql("CREATE INDEX [IX_Products_Name] ON [Products] ([Name]);");
        }
    }
}
