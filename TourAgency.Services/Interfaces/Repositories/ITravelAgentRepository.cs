using TourAgency.Entities.Entities.Employee;
namespace TourAgency.Services.Interfaces.Repositories;

public interface ITravelAgentRepository : IBaseRepository<TravelAgent>
{
    (IEnumerable<TravelAgent> Items, int TotalCount) GetTravelAgentsWithOrders(int page, int pageSize);
}
