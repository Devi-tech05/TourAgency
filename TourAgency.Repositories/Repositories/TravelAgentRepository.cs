using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class TravelAgentRepository : BaseRepository<TravelAgent>, ITravelAgentRepository
{
    public TravelAgentRepository(TourAgencyDbContext context) : base(context) { }
}
