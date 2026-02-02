using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCasaMinhaDivida.Migrations
{
    /// <inheritdoc />
    public partial class SomeExtraAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "RealEstateAgencies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "RealEstateAgencies");
        }
    }
}
