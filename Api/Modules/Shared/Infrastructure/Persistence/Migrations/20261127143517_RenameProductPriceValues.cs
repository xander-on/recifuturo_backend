using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Modules.Shared.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameProductPriceValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "value_a",
                table: "product_prices",
                newName: "low");

            migrationBuilder.RenameColumn(
                name: "value_b",
                table: "product_prices",
                newName: "normal");

            migrationBuilder.RenameColumn(
                name: "value_c",
                table: "product_prices",
                newName: "high");

            migrationBuilder.DropColumn(
                name: "value_d",
                table: "product_prices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "value_d",
                table: "product_prices",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.RenameColumn(
                name: "low",
                table: "product_prices",
                newName: "value_a");

            migrationBuilder.RenameColumn(
                name: "normal",
                table: "product_prices",
                newName: "value_b");

            migrationBuilder.RenameColumn(
                name: "high",
                table: "product_prices",
                newName: "value_c");
        }
    }
}
