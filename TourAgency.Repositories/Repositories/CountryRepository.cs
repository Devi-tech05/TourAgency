using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class CountryRepository : ICountryRepository
{
    private readonly TourAgencyDbContext _context;

    public CountryRepository(TourAgencyDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
}