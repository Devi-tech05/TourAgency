using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Repositories;

public interface ITourDetailsRepository : IBaseRepository<TourDetails>
{
    Task<IEnumerable<TourDetails>> GetByTourIdWithDetailsAsync(int tourId);
}
