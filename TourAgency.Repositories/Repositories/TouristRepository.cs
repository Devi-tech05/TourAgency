using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext context) : base(context) { }
}
