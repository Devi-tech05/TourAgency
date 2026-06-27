using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public sealed class TourDetailsRepository : BaseRepository<TourDetails>, ITourDetailsRepository
{
    public TourDetailsRepository(TourAgencyDbContext context) : base(context) { }
}
