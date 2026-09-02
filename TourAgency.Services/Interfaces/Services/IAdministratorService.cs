using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Contracts.Requests.Employees;

namespace TourAgency.Services.Interfaces.Services;

public interface IAdministratorService : IBaseService<Administrator>
{
    TravelAgent AddAgent(CreateEmployeeRequest request);
    void DeleteAgent(int id);
    void AssignRole(int agentId, Role role);
}
