using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

//Todo: Make all Repositories Internal
public sealed class CityRepository : BaseRepository<City>, ICityRepository
{
    public CityRepository(TourAgencyDbContext context) : base(context) { }
}
