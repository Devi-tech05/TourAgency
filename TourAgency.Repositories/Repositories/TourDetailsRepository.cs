using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourDetailsRepository(TourAgencyDbContext context) : BaseRepository<TourDetails>(context), ITourDetailsRepository
{
    private readonly TourAgencyDbContext _context = context;

    public async Task<IEnumerable<TourDetails>> GetByTourIdWithDetailsAsync(int tourId) =>
        await _context.Set<TourDetails>()
            .AsNoTracking()
            .Where(td => td.TourId == tourId)
            .Include(td => td.City)
            .ThenInclude(c => c.Country)
            .Include(td => td.Hotel)
            .ToListAsync();
}
