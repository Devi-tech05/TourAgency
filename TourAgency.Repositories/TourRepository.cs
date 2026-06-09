using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories;

public sealed class TourRepository : BaseRepository<Tour>, ITourRepository
{
    public TourRepository(TourAgencyDbContext context) : base(context) { }
}
