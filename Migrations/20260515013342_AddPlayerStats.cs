using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WNBAFantasy.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "BlocksPerGame",
                table: "Players",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ThreePointersMade",
                table: "Players",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlocksPerGame",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ThreePointersMade",
                table: "Players");
        }
    }
}
