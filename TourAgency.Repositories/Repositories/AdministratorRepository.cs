using TourAgency.Entities.Entities.Employee;
using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class AdministratorRepository : BaseRepository<Administrator>, IAdministratorRepository
{
    public AdministratorRepository(TourAgencyDbContext context) : base(context) { }
}
