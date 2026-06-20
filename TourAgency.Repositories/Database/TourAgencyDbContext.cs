using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Logs;

namespace TourAgency.Repositories.Database;

public sealed class TourAgencyDbContext : DbContext
{
    public TourAgencyDbContext(DbContextOptions<TourAgencyDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourAgencyDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Tour> Tours { get; set; }
    public DbSet<Tourist> Tourists { get; set; }
    public DbSet<TouristTourLog> TouristTourLogs { get; set; }
}