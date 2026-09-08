using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourRepository(TourAgencyDbContext context) : BaseRepository<Tour>(context), ITourRepository
{
    private readonly TourAgencyDbContext _context = context;

    public (IEnumerable<Tour> Items, int TotalCount) GetToursWithDetails(bool activeOnly, int page, int pageSize)
    {
        var filtered = _context.Tours.AsNoTracking();

        if (activeOnly)
            filtered = filtered.Where(t => t.IsActive);

        var totalCount = filtered.Count();

        var items = filtered
            .OrderBy(t => t.StartDate)
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(t => t.TourDetails)
            .ThenInclude(td => td.City)
            .ThenInclude(c => c.Country)
            .Include(t => t.TourDetails)
            .ThenInclude(td => td.Hotel)
            .AsSplitQuery()
            .ToList();

        return (items, totalCount);
    }
}
