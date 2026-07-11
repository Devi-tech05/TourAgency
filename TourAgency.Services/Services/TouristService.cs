using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class TouristService : BaseService<Tourist>, ITouristService
{
    public TouristService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TouristRepository) { }

}
