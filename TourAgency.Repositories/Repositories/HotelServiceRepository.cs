using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class HotelServiceRepository : BaseRepository<HotelService>, IHotelServiceRepository
{
    public HotelServiceRepository(TourAgencyDbContext context) : base(context) { }
}
