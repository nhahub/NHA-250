using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Place_App.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkspacePricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PricePerDay",
                table: "Workspaces",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerHour",
                table: "Workspaces",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerMonth",
                table: "Workspaces",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PricePerDay",
                table: "Workspaces");

            migrationBuilder.DropColumn(
                name: "PricePerHour",
                table: "Workspaces");

            migrationBuilder.DropColumn(
                name: "PricePerMonth",
                table: "Workspaces");
        }
    }
}
