using TourAgency.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class CityService : BaseService<City>, ICityService
{
    public CityService(IUnitOfWork unitOfWork)
        : base(unitOfWork.CityRepository) { }
}
