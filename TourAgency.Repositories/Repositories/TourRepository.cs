using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourRepository : BaseRepository<Tour>, ITourRepository
{
    public TourRepository(TourAgencyDbContext context) : base(context) { }
}
