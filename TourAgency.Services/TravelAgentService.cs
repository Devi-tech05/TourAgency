using TourAgency.Entities.Entities.Employee;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Tourists;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class TravelAgentService : BaseService<TravelAgent>, ITravelAgentService
{
    private readonly IUnitOfWork _unitOfWork;

    public TravelAgentService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TravelAgentRepository)
    {
        _unitOfWork = unitOfWork;
    }

    public (IEnumerable<TravelAgent> Items, int TotalCount) GetAgents(int page, int pageSize) =>
        _unitOfWork.TravelAgentRepository.GetTravelAgentsWithOrders(page, pageSize);

    public static int SaveTouristPresonalData(TouristRequest tourist)
    {
        throw new NotImplementedException();
    }

    public static int GetTouristsOrderedTours(int touristId)
    {
        throw new NotImplementedException();
    }
}
