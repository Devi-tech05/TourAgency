using TourAgency.Entities.Entities.Employee;
using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TravelAgentRepository : BaseRepository<TravelAgent>, ITravelAgentRepository
{
    public TravelAgentRepository(TourAgencyDbContext context) : base(context) { }
}
