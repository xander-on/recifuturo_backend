using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Modules.Shared.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MoveProductPriceIdToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "price_id",
                table: "products",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(@"
                WITH ranked AS (
                    SELECT id, ROW_NUMBER() OVER (
                        PARTITION BY product_id
                        ORDER BY created_at DESC, id DESC
                    ) AS rn
                    FROM product_prices
                    WHERE is_deleted = 0
                )
                UPDATE pp
                SET is_deleted = 1,
                    is_active = 0,
                    updated_at = SYSUTCDATETIME()
                FROM product_prices pp
                INNER JOIN ranked r ON r.id = pp.id
                WHERE r.rn > 1;

                DECLARE @unitMeasureId uniqueidentifier;

                SELECT TOP 1 @unitMeasureId = id
                FROM unit_measures
                WHERE is_deleted = 0
                ORDER BY name;

                IF @unitMeasureId IS NULL
                   AND EXISTS (
                       SELECT 1
                       FROM products p
                       WHERE NOT EXISTS (
                           SELECT 1
                           FROM product_prices pp
                           WHERE pp.product_id = p.id
                             AND pp.is_deleted = 0
                       )
                   )
                    THROW 50000, 'No active unit measure available to backfill product prices.', 1;

                INSERT INTO product_prices (
                    id, product_id, unit_measure_id,
                    value_a, value_b, value_c, value_d,
                    created_at, updated_at, is_active, is_deleted
                )
                SELECT
                    NEWID(), p.id, @unitMeasureId,
                    NULL, NULL, NULL, NULL,
                    SYSUTCDATETIME(), SYSUTCDATETIME(), 1, 0
                FROM products p
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM product_prices pp
                    WHERE pp.product_id = p.id
                      AND pp.is_deleted = 0
                );

                UPDATE p
                SET price_id = (
                    SELECT TOP 1 pp.id
                    FROM product_prices pp
                    WHERE pp.product_id = p.id
                      AND pp.is_deleted = 0
                    ORDER BY pp.created_at DESC, pp.id DESC
                )
                FROM products p;

                IF EXISTS (SELECT 1 FROM products WHERE price_id IS NULL)
                    THROW 50001, 'Products without an active price found.', 1;

                ALTER TABLE products ALTER COLUMN price_id uniqueidentifier NOT NULL;
            ");

            migrationBuilder.DropForeignKey(
                name: "fk_product_prices_products_product_id",
                table: "product_prices");

            migrationBuilder.DropIndex(
                name: "ix_product_prices_product_id",
                table: "product_prices");

            migrationBuilder.DropColumn(
                name: "product_id",
                table: "product_prices");

            migrationBuilder.CreateIndex(
                name: "ix_products_price_id",
                table: "products",
                column: "price_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_products_product_prices_price_id",
                table: "products",
                column: "price_id",
                principalTable: "product_prices",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_product_prices_price_id",
                table: "products");

            migrationBuilder.AddColumn<Guid>(
                name: "product_id",
                table: "product_prices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(@"
                DELETE FROM product_prices
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM products p
                    WHERE p.price_id = product_prices.id
                );

                UPDATE pp
                SET product_id = (
                    SELECT TOP 1 p.id
                    FROM products p
                    WHERE p.price_id = pp.id
                )
                FROM product_prices pp;

                IF EXISTS (SELECT 1 FROM product_prices WHERE product_id IS NULL)
                    THROW 50002, 'Prices without a product found.', 1;

                ALTER TABLE product_prices ALTER COLUMN product_id uniqueidentifier NOT NULL;
            ");

            migrationBuilder.DropIndex(
                name: "ix_products_price_id",
                table: "products");

            migrationBuilder.DropColumn(
                name: "price_id",
                table: "products");

            migrationBuilder.CreateIndex(
                name: "ix_product_prices_product_id",
                table: "product_prices",
                column: "product_id");

            migrationBuilder.AddForeignKey(
                name: "fk_product_prices_products_product_id",
                table: "product_prices",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
