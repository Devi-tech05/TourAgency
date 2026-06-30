using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class TourService : BaseService<Tour>, ITourService
{
    public TourService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TourRepository) { }
}
