using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_unit_measures_name",
                table: "unit_measures");

            migrationBuilder.DropIndex(
                name: "ix_products_name",
                table: "products");

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "unit_measures",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "recyclers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "products",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "product_prices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE [unit_measures] SET [is_deleted] = 1 WHERE [is_active] = 0");
            migrationBuilder.Sql("UPDATE [recyclers] SET [is_deleted] = 1 WHERE [is_active] = 0");
            migrationBuilder.Sql("UPDATE [products] SET [is_deleted] = 1 WHERE [is_active] = 0");
            migrationBuilder.Sql("UPDATE [product_prices] SET [is_deleted] = 1 WHERE [is_active] = 0");

            migrationBuilder.CreateIndex(
                name: "ix_unit_measures_name",
                table: "unit_measures",
                column: "name",
                unique: true,
                filter: "is_deleted = 0");

            migrationBuilder.CreateIndex(
                name: "ix_products_name",
                table: "products",
                column: "name",
                unique: true,
                filter: "is_deleted = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_unit_measures_name",
                table: "unit_measures");

            migrationBuilder.DropIndex(
                name: "ix_products_name",
                table: "products");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "unit_measures");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "recyclers");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "products");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "product_prices");

            migrationBuilder.CreateIndex(
                name: "ix_unit_measures_name",
                table: "unit_measures",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_products_name",
                table: "products",
                column: "name",
                unique: true);
        }
    }
}
