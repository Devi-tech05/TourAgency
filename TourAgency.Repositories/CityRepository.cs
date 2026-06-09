using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories;

public sealed class CityRepository : BaseRepository<City>, ICityRepository
{
    public CityRepository(TourAgencyDbContext context) : base(context) { }
}
