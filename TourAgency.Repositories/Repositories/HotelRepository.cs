using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(TourAgencyDbContext context) : base(context) { }
}
