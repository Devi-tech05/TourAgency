using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class AdministratorRepository : BaseRepository<Administrator>, IAdministratorRepository
{
    public AdministratorRepository(TourAgencyDbContext context) : base(context) { }
}
