using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCasaMinhaDivida.Migrations
{
    /// <inheritdoc />
    public partial class GarageChangeFromBoolToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasGarage",
                table: "Houses");

            migrationBuilder.AddColumn<int>(
                name: "Garages",
                table: "Houses",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Garages",
                table: "Houses");

            migrationBuilder.AddColumn<bool>(
                name: "HasGarage",
                table: "Houses",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
