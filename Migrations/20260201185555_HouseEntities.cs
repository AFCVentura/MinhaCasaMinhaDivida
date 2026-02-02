using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhaCasaMinhaDivida.Migrations
{
    /// <inheritdoc />
    public partial class HouseEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Street",
                table: "Houses",
                newName: "SecurityDepositTaxType");

            migrationBuilder.RenameColumn(
                name: "SourceSite",
                table: "Houses",
                newName: "ContactPhone");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Houses",
                newName: "SalePrice");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Houses",
                newName: "ContactName");

            migrationBuilder.AlterColumn<string>(
                name: "ListingType",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AddressId",
                table: "Houses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Bathrooms",
                table: "Houses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CondominiumFee",
                table: "Houses",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CondominiumFeeTaxType",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "EstimatedMortgagePaymentsNumber",
                table: "Houses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "HasAirConditioner",
                table: "Houses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasConcierge",
                table: "Houses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasElevator",
                table: "Houses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasGarage",
                table: "Houses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "HouseSourceId",
                table: "Houses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "HousingType",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "IPTUMonthly",
                table: "Houses",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "IPTUTaxType",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ITBITaxType",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RealEstateAgencyId",
                table: "Houses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RentPrice",
                table: "Houses",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RentalInsuranceTaxType",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "HouseFinancingSimulations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HouseId = table.Column<int>(type: "int", nullable: false),
                    Program = table.Column<int>(type: "int", nullable: false),
                    SimulatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseFinancingSimulations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseFinancingSimulations_Houses_HouseId",
                        column: x => x.HouseId,
                        principalTable: "Houses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HouseSources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseSources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RealEstateAgencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstagramUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RealEstateAgencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FinancingAmortizationSimulations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    System = table.Column<int>(type: "int", nullable: false),
                    FirstInstallment = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastInstallment = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InstallmentCount = table.Column<int>(type: "int", nullable: false),
                    DownPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InterestRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HouseFinancingSimulationId = table.Column<int>(type: "int", nullable: false),
                    HouseFinancingSimulationId1 = table.Column<int>(type: "int", nullable: true),
                    HouseFinancingSimulationId2 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancingAmortizationSimulations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancingAmortizationSimulations_HouseFinancingSimulations_HouseFinancingSimulationId",
                        column: x => x.HouseFinancingSimulationId,
                        principalTable: "HouseFinancingSimulations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinancingAmortizationSimulations_HouseFinancingSimulations_HouseFinancingSimulationId1",
                        column: x => x.HouseFinancingSimulationId1,
                        principalTable: "HouseFinancingSimulations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FinancingAmortizationSimulations_HouseFinancingSimulations_HouseFinancingSimulationId2",
                        column: x => x.HouseFinancingSimulationId2,
                        principalTable: "HouseFinancingSimulations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Houses_AddressId",
                table: "Houses",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Houses_HouseSourceId",
                table: "Houses",
                column: "HouseSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Houses_RealEstateAgencyId",
                table: "Houses",
                column: "RealEstateAgencyId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingAmortizationSimulations_HouseFinancingSimulationId_System",
                table: "FinancingAmortizationSimulations",
                columns: new[] { "HouseFinancingSimulationId", "System" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinancingAmortizationSimulations_HouseFinancingSimulationId1",
                table: "FinancingAmortizationSimulations",
                column: "HouseFinancingSimulationId1",
                unique: true,
                filter: "[HouseFinancingSimulationId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingAmortizationSimulations_HouseFinancingSimulationId2",
                table: "FinancingAmortizationSimulations",
                column: "HouseFinancingSimulationId2",
                unique: true,
                filter: "[HouseFinancingSimulationId2] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HouseFinancingSimulations_HouseId",
                table: "HouseFinancingSimulations",
                column: "HouseId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Houses_Addresses_AddressId",
                table: "Houses",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Houses_HouseSources_HouseSourceId",
                table: "Houses",
                column: "HouseSourceId",
                principalTable: "HouseSources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Houses_RealEstateAgencies_RealEstateAgencyId",
                table: "Houses",
                column: "RealEstateAgencyId",
                principalTable: "RealEstateAgencies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Houses_Addresses_AddressId",
                table: "Houses");

            migrationBuilder.DropForeignKey(
                name: "FK_Houses_HouseSources_HouseSourceId",
                table: "Houses");

            migrationBuilder.DropForeignKey(
                name: "FK_Houses_RealEstateAgencies_RealEstateAgencyId",
                table: "Houses");

            migrationBuilder.DropTable(
                name: "FinancingAmortizationSimulations");

            migrationBuilder.DropTable(
                name: "HouseSources");

            migrationBuilder.DropTable(
                name: "RealEstateAgencies");

            migrationBuilder.DropTable(
                name: "HouseFinancingSimulations");

            migrationBuilder.DropIndex(
                name: "IX_Houses_AddressId",
                table: "Houses");

            migrationBuilder.DropIndex(
                name: "IX_Houses_HouseSourceId",
                table: "Houses");

            migrationBuilder.DropIndex(
                name: "IX_Houses_RealEstateAgencyId",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "Bathrooms",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "CondominiumFee",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "CondominiumFeeTaxType",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "EstimatedMortgagePaymentsNumber",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "HasAirConditioner",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "HasConcierge",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "HasElevator",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "HasGarage",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "HouseSourceId",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "HousingType",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "IPTUMonthly",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "IPTUTaxType",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "ITBITaxType",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "RealEstateAgencyId",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "RentPrice",
                table: "Houses");

            migrationBuilder.DropColumn(
                name: "RentalInsuranceTaxType",
                table: "Houses");

            migrationBuilder.RenameColumn(
                name: "SecurityDepositTaxType",
                table: "Houses",
                newName: "Street");

            migrationBuilder.RenameColumn(
                name: "SalePrice",
                table: "Houses",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "ContactPhone",
                table: "Houses",
                newName: "SourceSite");

            migrationBuilder.RenameColumn(
                name: "ContactName",
                table: "Houses",
                newName: "Number");

            migrationBuilder.AlterColumn<int>(
                name: "ListingType",
                table: "Houses",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Street",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Addresses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
