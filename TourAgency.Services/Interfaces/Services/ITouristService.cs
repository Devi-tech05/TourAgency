using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Services;

public interface ITouristService : IBaseService<Tourist>
{
    (IEnumerable<Tourist> Items, int TotalCount) GetCustomers(int page, int pageSize);
}
