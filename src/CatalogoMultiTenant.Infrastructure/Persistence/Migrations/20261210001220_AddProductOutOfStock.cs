using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogoMultiTenant.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProductOutOfStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OutOfStock",
                table: "Products",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OutOfStock",
                table: "Products");
        }
    }
}
