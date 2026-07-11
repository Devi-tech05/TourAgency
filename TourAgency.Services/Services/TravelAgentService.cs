using TourAgency.Entities.Entities.Employee;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services.DTOs.Tourists;
using TourAgency.Services.Services.RootServices;

namespace TourAgency.Services.Services;

public class TravelAgentService : BaseService<TravelAgent>, ITravelAgentService
{
    public TravelAgentService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TravelAgentRepository) { }

    public static int SaveTouristPresonalData(TouristDto tourist)
    {
        throw new NotImplementedException();
    }

    public static int GetTouristsOrderedTours(int touristId)
    {
        throw new NotImplementedException();
    }
}
