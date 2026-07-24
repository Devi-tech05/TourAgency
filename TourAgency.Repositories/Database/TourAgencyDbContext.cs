using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Logs;

namespace TourAgency.Repositories.Database;

public sealed class TourAgencyDbContext : DbContext
{
    public TourAgencyDbContext(DbContextOptions<TourAgencyDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourAgencyDbContext).Assembly);
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>().ToTable("Employees");
        modelBuilder.Entity<Administrator>().ToTable("Administrators");
        modelBuilder.Entity<TravelAgent>().ToTable("TravelAgents");
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Tour> Tours { get; set; }
    public DbSet<Tourist> Tourists { get; set; }
    public DbSet<TouristTourLog> TouristTourLogs { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Administrator> Administrators { get; set; }
    public DbSet<TravelAgent> TravelAgents { get; set; }
    public DbSet<Order> Orders { get; set; }    
}