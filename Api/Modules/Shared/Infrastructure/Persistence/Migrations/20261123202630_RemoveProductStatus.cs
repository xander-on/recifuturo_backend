using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProductStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE [products] SET [is_active] = CASE WHEN [status] = 1 THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END");

            migrationBuilder.DropColumn(
                name: "status",
                table: "products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "products",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(
                "UPDATE [products] SET [status] = CASE WHEN [is_active] = 1 THEN 1 ELSE 0 END");
        }
    }
}
