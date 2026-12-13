using TourAgency.Entities.Entities.Employee;
namespace TourAgency.Services.Interfaces.Services;

public interface ITravelAgentService : IBaseService<TravelAgent>
{
    (IEnumerable<TravelAgent> Items, int TotalCount) GetAgents(int page, int pageSize);
}
