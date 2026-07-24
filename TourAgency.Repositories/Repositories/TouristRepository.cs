using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext context) : base(context) { }
}
