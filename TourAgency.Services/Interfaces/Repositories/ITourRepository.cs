using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Repositories;

public interface ITourRepository : IBaseRepository<Tour>
{
    IEnumerable<Tour> GetActiveToursWithDetails();
}
