using TourAgency.Entities.Entities;
using TourAgency.Entities.Logs;
using TourAgency.Contracts.Requests.Tours;

namespace TourAgency.Services.Interfaces.Services;

public interface ITourService : IBaseService<Tour>
{
    Tour CreateTour(CreateTourRequest request);
    Tour ChangeTour(ChangeTourRequest request);
    void ActivateTour(int id);
    void DeactivateTour(int id);
    IEnumerable<Tour> SearchTours(string destination, DateTime? startDate, DateTime? endDate);
    Task<IEnumerable<Tour>> SearchToursAsync(string destination, DateTime? startDate, DateTime? endDate);
    IEnumerable<TourDetails> GetTourDetails(int id);
    Task<IEnumerable<TourDetails>> GetTourDetailsAsync(int id);
    (IEnumerable<Tour> Items, int TotalCount) GetTours(bool activeOnly, int page, int pageSize);

    (IEnumerable<Tour> Items, int TotalCount) SearchToursPaged(
        string? query, string? region, decimal? maxPrice, int? minDays, int? maxDays,
        int? month, double? minRating, string? sortBy, int page, int pageSize);
}