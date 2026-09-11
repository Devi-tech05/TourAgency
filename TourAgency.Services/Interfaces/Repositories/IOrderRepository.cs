using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Repositories;

public interface IOrderRepository : IBaseRepository<Order>
{
    Task<IEnumerable<Order>> GetByTouristIdAsync(int touristId);
}
