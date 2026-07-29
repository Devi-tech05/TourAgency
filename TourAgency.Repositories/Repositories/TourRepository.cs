using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourRepository(TourAgencyDbContext context) : BaseRepository<Tour>(context), ITourRepository
{
    private readonly TourAgencyDbContext _context = context;

    public IEnumerable<Tour> GetActiveToursWithDetails() =>
        [.. _context.Tours
        .Where(t => t.IsActive)
        .Include(t => t.TourDetails)
        .ThenInclude(td => td.City)
        .ThenInclude(c => c.Country)
        .Include(t => t.TourDetails)
        .ThenInclude(td => td.Hotel)];
}
