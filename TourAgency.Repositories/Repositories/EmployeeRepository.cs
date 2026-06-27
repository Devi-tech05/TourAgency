using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class EmployeeRepository : BaseRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(TourAgencyDbContext context) : base(context) { }
}
