using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Modules.Shared.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeProductPriceNormalRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE product_prices
                SET price_low = CASE WHEN price_low <= 0 THEN 0.01 ELSE price_low END,
                    price_normal = CASE WHEN price_normal IS NULL OR price_normal <= 0 THEN 0.01 ELSE price_normal END,
                    price_high = CASE WHEN price_high <= 0 THEN 0.01 ELSE price_high END,
                    updated_at = SYSUTCDATETIME()
                WHERE price_low <= 0
                   OR price_normal IS NULL
                   OR price_normal <= 0
                   OR price_high <= 0;
            ");

            migrationBuilder.AlterColumn<decimal>(
                name: "price_normal",
                table: "product_prices",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "price_normal",
                table: "product_prices",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);
        }
    }
}
