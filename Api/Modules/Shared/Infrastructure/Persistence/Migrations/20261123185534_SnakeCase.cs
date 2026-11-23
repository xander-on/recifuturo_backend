using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SnakeCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductPrices_Products_ProductId",
                table: "ProductPrices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UnitMeasures",
                table: "UnitMeasures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Recyclers",
                table: "Recyclers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Products",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductPrices",
                table: "ProductPrices");

            migrationBuilder.RenameTable(
                name: "ProductPrices",
                newName: "product_prices");

            migrationBuilder.RenameTable(
                name: "UnitMeasures",
                newName: "unit_measures");

            migrationBuilder.RenameTable(
                name: "Recyclers",
                newName: "recyclers");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "products");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "recyclers",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "recyclers",
                newName: "gender");

            migrationBuilder.RenameColumn(
                name: "Ci",
                table: "recyclers",
                newName: "ci");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "recyclers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "recyclers",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "recyclers",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "recyclers",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "products",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "products",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "products",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "products",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "products",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "products",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_Products_Name",
                table: "products",
                newName: "ix_products_name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "product_prices",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ValueD",
                table: "product_prices",
                newName: "value_d");

            migrationBuilder.RenameColumn(
                name: "ValueC",
                table: "product_prices",
                newName: "value_c");

            migrationBuilder.RenameColumn(
                name: "ValueB",
                table: "product_prices",
                newName: "value_b");

            migrationBuilder.RenameColumn(
                name: "ValueA",
                table: "product_prices",
                newName: "value_a");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "product_prices",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "UnitMeasureId",
                table: "product_prices",
                newName: "unit_measure_id");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "product_prices",
                newName: "product_id");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "product_prices",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "product_prices",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_ProductPrices_UnitMeasureId",
                table: "product_prices",
                newName: "ix_product_prices_unit_measure_id");

            migrationBuilder.RenameIndex(
                name: "IX_ProductPrices_ProductId",
                table: "product_prices",
                newName: "ix_product_prices_product_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "unit_measures",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Abbreviation",
                table: "unit_measures",
                newName: "abbreviation");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "unit_measures",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "unit_measures",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "unit_measures",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "unit_measures",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_UnitMeasures_Name",
                table: "unit_measures",
                newName: "ix_unit_measures_name");

            migrationBuilder.AddPrimaryKey(
                name: "pk_unit_measures",
                table: "unit_measures",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_recyclers",
                table: "recyclers",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_products",
                table: "products",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_product_prices",
                table: "product_prices",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_product_prices_products_product_id",
                table: "product_prices",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_product_prices_products_product_id",
                table: "product_prices");

            migrationBuilder.DropPrimaryKey(
                name: "pk_unit_measures",
                table: "unit_measures");

            migrationBuilder.DropPrimaryKey(
                name: "pk_recyclers",
                table: "recyclers");

            migrationBuilder.DropPrimaryKey(
                name: "pk_products",
                table: "products");

            migrationBuilder.DropPrimaryKey(
                name: "pk_product_prices",
                table: "product_prices");

            migrationBuilder.RenameTable(
                name: "product_prices",
                newName: "ProductPrices");

            migrationBuilder.RenameTable(
                name: "unit_measures",
                newName: "UnitMeasures");

            migrationBuilder.RenameTable(
                name: "recyclers",
                newName: "Recyclers");

            migrationBuilder.RenameTable(
                name: "products",
                newName: "Products");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Recyclers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "gender",
                table: "Recyclers",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "ci",
                table: "Recyclers",
                newName: "Ci");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Recyclers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Recyclers",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "Recyclers",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Recyclers",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Products",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Products",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Products",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "Products",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "Products",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Products",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_products_name",
                table: "Products",
                newName: "IX_Products_Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "ProductPrices",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "value_d",
                table: "ProductPrices",
                newName: "ValueD");

            migrationBuilder.RenameColumn(
                name: "value_c",
                table: "ProductPrices",
                newName: "ValueC");

            migrationBuilder.RenameColumn(
                name: "value_b",
                table: "ProductPrices",
                newName: "ValueB");

            migrationBuilder.RenameColumn(
                name: "value_a",
                table: "ProductPrices",
                newName: "ValueA");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "ProductPrices",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "unit_measure_id",
                table: "ProductPrices",
                newName: "UnitMeasureId");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "ProductPrices",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "ProductPrices",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "ProductPrices",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_product_prices_unit_measure_id",
                table: "ProductPrices",
                newName: "IX_ProductPrices_UnitMeasureId");

            migrationBuilder.RenameIndex(
                name: "ix_product_prices_product_id",
                table: "ProductPrices",
                newName: "IX_ProductPrices_ProductId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "UnitMeasures",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "abbreviation",
                table: "UnitMeasures",
                newName: "Abbreviation");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "UnitMeasures",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "UnitMeasures",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "UnitMeasures",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "UnitMeasures",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_unit_measures_name",
                table: "UnitMeasures",
                newName: "IX_UnitMeasures_Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UnitMeasures",
                table: "UnitMeasures",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Recyclers",
                table: "Recyclers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductPrices",
                table: "ProductPrices",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductPrices_Products_ProductId",
                table: "ProductPrices",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
