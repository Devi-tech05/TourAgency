using TourAgency.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class CountryRepository : BaseRepository<Country>, ICountryRepository
{
    public CountryRepository(TourAgencyDbContext context) : base(context) { }
}
