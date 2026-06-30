using TourAgency.Entities.Entities.Employee;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class EmployeeService : BaseService<Employee>, IEmployeeService
{
    public EmployeeService(IUnitOfWork unitOfWork)
        : base(unitOfWork.EmployeeRepository) { }
}
