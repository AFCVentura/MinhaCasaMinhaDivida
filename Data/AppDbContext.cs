using Microsoft.EntityFrameworkCore;
using MinhaCasaMinhaDivida.Models.Houses;
using MinhaCasaMinhaDivida.Models.Locations;

namespace MinhaCasaMinhaDivida.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdministrativeLocation>(entity =>
        {
            entity.HasOne(a => a.Country)
                .WithMany()
                .HasForeignKey(a => a.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.State)
                .WithMany()
                .HasForeignKey(a => a.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.City)
                .WithMany()
                .HasForeignKey(a => a.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.CityRegion)
                .WithMany()
                .HasForeignKey(a => a.CityRegionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Neighborhood)
                .WithMany()
                .HasForeignKey(a => a.NeighborhoodId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<House>(entity => 
        {
            // FK do Financiamento
            // Delete Cascade: Apaga casa > Apaga financiamento dela
            entity.HasOne(h => h.FinancingSimulation)
                .WithOne(fs => fs.House)
                .HasForeignKey<HouseFinancingSimulation>(fs => fs.HouseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enum do tipo de moradia, convertido para salvar como string no banco
            entity
                .Property(x => x.HousingType)
                .HasConversion<string>();

            // Enum do tipo de contrato, convertido para salvar como string no banco
            entity
                .Property(x => x.ListingType)
                .HasConversion<string>();

            // Enum do tipo de taxa do ITBI de compra, convertido para salvar como string no banco
            entity
                .Property(x => x.ITBITaxType)
                .HasConversion<string>();

            // Enum do tipo de taxa de seguro-fiança de aluguel, convertido para salvar como string no banco
            entity
                .Property(x => x.RentalInsuranceTaxType)
                .HasConversion<string>();

            // Enum do tipo de taxa de caução de aluguel, convertido para salvar como string no banco
            entity
                .Property(x => x.SecurityDepositTaxType)
                .HasConversion<string>();

            // Enum do tipo de taxa do IPTU, convertido para salvar como string no banco
            entity
                .Property(x => x.IPTUTaxType)
                .HasConversion<string>();

            // Enum do tipo de taxa de condomínio, convertido para salvar como string no banco
            entity
                .Property(x => x.CondominiumFeeTaxType)
                .HasConversion<string>();

        });

        // HouseFinancingSimulation
        modelBuilder.Entity<HouseFinancingSimulation>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.House)
                .WithOne(h => h.FinancingSimulation)
                .HasForeignKey<HouseFinancingSimulation>(x => x.HouseId)
                .OnDelete(DeleteBehavior.Cascade);

            // SAC
            builder.HasOne(x => x.SAC)
                .WithOne()
                .HasForeignKey<FinancingAmortizationSimulation>(x => x.HouseFinancingSimulationId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            // PRICE
            builder.HasOne(x => x.PRICE)
                .WithOne()
                .HasForeignKey<FinancingAmortizationSimulation>(x => x.HouseFinancingSimulationId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);
        });

        // FinancingAmortizationSimulation
        modelBuilder.Entity<FinancingAmortizationSimulation>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.System)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.HouseFinancingSimulationId,
                x.System
            })
            .IsUnique();

            builder.HasOne(x => x.HouseFinancingSimulation)
                .WithMany()
                .HasForeignKey(x => x.HouseFinancingSimulationId);
        });
    }

    #region House
    public DbSet<House> Houses => Set<House>(); // Moradias
    public DbSet<HouseFinancingSimulation> HouseFinancingSimulations => Set<HouseFinancingSimulation>(); // Financiamento
    public DbSet<FinancingAmortizationSimulation> FinancingAmortizationSimulations => Set<FinancingAmortizationSimulation>(); // Amortização
    public DbSet<HouseSource> HouseSources => Set<HouseSource>(); // Onde encontrei a moradia
    public DbSet<RealEstateAgency> RealEstateAgencies => Set<RealEstateAgency>(); // Imobiliarias
    #endregion

    #region Location
    public DbSet<Country> Countries => Set<Country>(); // Países
    public DbSet<State> States => Set<State>(); // Estados
    public DbSet<City> Cities => Set<City>(); // Cidades
    public DbSet<CityRegion> CityRegions => Set<CityRegion>(); // Regiões da cidade
    public DbSet<Neighborhood> Neighborhoods => Set<Neighborhood>(); // Bairros
    public DbSet<AdministrativeLocation> AdministrativeLocations => Set<AdministrativeLocation>(); // União das localizações acima
    public DbSet<Address> Addresses => Set<Address>(); // União das acima + rua e número
    #endregion
}
