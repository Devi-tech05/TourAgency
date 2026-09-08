using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Repositories;

public interface ITourRepository : IBaseRepository<Tour>
{
    (IEnumerable<Tour> Items, int TotalCount) GetToursWithDetails(bool activeOnly, int page, int pageSize);
}
