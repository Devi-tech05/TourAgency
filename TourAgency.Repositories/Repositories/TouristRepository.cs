using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    private readonly TourAgencyDbContext _context;

    public TouristRepository(TourAgencyDbContext context) : base(context)
    {
        _context = context;
    }

    public (IEnumerable<Tourist> Items, int TotalCount) GetTouristsWithOrders(int page, int pageSize)
    {
        var query = _context.Set<Tourist>().AsNoTracking();

        var totalCount = query.Count();

        var items = query
            .OrderBy(t => t.LastName)
            .ThenBy(t => t.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(t => t.Orders)
            .AsSplitQuery()
            .ToList();

        return (items, totalCount);
    }
}
