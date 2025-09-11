using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceCatalogue.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCanAccessDevAndProdColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanAccessDev",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanAccessProd",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanAccessDev",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanAccessProd",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
