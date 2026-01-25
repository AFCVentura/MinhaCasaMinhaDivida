using Microsoft.EntityFrameworkCore;
using MinhaCasaMinhaDivida.Models;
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
    }


    public DbSet<House> Houses => Set<House>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<State> States => Set<State>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<CityRegion> CityRegions => Set<CityRegion>();
    public DbSet<Neighborhood> Neighborhoods => Set<Neighborhood>();
    public DbSet<AdministrativeLocation> AdministrativeLocations => Set<AdministrativeLocation>();
    public DbSet<Address> Addresses => Set<Address>();
}
