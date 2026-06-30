using TourAgency.Entities.Entities.Employee;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class TravelAgentService : BaseService<TravelAgent>, ITravelAgentService
{
    public TravelAgentService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TravelAgentRepository) { }
}
