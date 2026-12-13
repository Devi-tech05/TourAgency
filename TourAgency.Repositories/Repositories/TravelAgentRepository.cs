using TourAgency.Entities.Entities.Employee;
using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TravelAgentRepository : BaseRepository<TravelAgent>, ITravelAgentRepository
{
    private readonly TourAgencyDbContext _context;

    public TravelAgentRepository(TourAgencyDbContext context) : base(context)
    {
        _context = context;
    }

    public (IEnumerable<TravelAgent> Items, int TotalCount) GetTravelAgentsWithOrders(int page, int pageSize)
    {
        var query = _context.Set<TravelAgent>().AsNoTracking();

        var totalCount = query.Count();

        var items = query
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(a => a.Orders)
            .AsSplitQuery()
            .ToList();

        return (items, totalCount);
    }
}
