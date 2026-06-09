using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories;

public sealed class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(TourAgencyDbContext context) : base(context) { }
}
