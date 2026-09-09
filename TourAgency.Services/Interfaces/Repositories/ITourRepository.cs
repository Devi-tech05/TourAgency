using TourAgency.Entities.Entities;

namespace TourAgency.Services.Interfaces.Repositories;

public interface ITourRepository : IBaseRepository<Tour>
{
    (IEnumerable<Tour> Items, int TotalCount) GetToursWithDetails(bool activeOnly, int page, int pageSize);

    (IEnumerable<Tour> Items, int TotalCount) SearchTours(
        string? query, string? region, decimal? maxPrice, int? minDays, int? maxDays,
        int? month, double? minRating, string? sortBy, int page, int pageSize);
}
