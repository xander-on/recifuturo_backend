using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Modules.Shared.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameProductPriceColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "normal",
                table: "product_prices",
                newName: "price_normal");

            migrationBuilder.RenameColumn(
                name: "low",
                table: "product_prices",
                newName: "price_low");

            migrationBuilder.RenameColumn(
                name: "high",
                table: "product_prices",
                newName: "price_high");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "price_normal",
                table: "product_prices",
                newName: "normal");

            migrationBuilder.RenameColumn(
                name: "price_low",
                table: "product_prices",
                newName: "low");

            migrationBuilder.RenameColumn(
                name: "price_high",
                table: "product_prices",
                newName: "high");
        }
    }
}
