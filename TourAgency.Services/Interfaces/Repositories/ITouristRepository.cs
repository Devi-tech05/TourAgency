using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Repositories;

public interface ITouristRepository : IBaseRepository<Tourist>
{
    (IEnumerable<Tourist> Items, int TotalCount) GetTouristsWithOrders(int page, int pageSize);
}
