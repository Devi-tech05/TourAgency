using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class EmployeeRepository : BaseRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(TourAgencyDbContext context) : base(context) { }
}
