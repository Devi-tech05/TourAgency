using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Repositories.Database;

public sealed class TourAgencyDbContext : DbContext
{
    public DbSet<Country> Countries { get; set; }
}