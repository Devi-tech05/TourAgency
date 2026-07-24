using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Models.Requests.Employees;

namespace TourAgency.Services.Interfaces.Services;

public interface IAdministratorService : IBaseService<Administrator>
{
    TravelAgent AddAgent(CreateTravelAgentRequest request);
    void DeleteAgent(int id);
    void AssignRole(int agentId, Role role);
}
