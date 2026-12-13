using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Enums;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class OrderRepository : BaseRepository<Order>, IOrderRepository
{
    private readonly TourAgencyDbContext _context;

    public OrderRepository(TourAgencyDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetByTouristIdAsync(int touristId) =>
        await _context.Set<Order>()
            .AsNoTracking()
            .Where(o => o.Tourist.Id == touristId && o.Status != OrderStatus.Cancelled)
            .Include(o => o.Tour)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
}
