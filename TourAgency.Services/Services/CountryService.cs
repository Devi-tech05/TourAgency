using TourAgency.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class CountryService : BaseService<Country>, ICountryService
{
    public CountryService(IUnitOfWork unitOfWork)
        : base(unitOfWork.CountryRepository) { }
}
