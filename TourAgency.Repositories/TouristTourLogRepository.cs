using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Logs;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories;

public sealed class TouristTourLogRepository : BaseRepository<TouristTourLog>, ITouristTourLogRepository
{
    public TouristTourLogRepository(TourAgencyDbContext context) : base(context) { }
}
