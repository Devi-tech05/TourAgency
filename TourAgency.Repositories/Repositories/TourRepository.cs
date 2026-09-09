using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Entities;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourRepository(TourAgencyDbContext context) : BaseRepository<Tour>(context), ITourRepository
{
    private readonly TourAgencyDbContext _context = context;

    public (IEnumerable<Tour> Items, int TotalCount) GetToursWithDetails(bool activeOnly, int page, int pageSize)
    {
        var filtered = _context.Tours.AsNoTracking();

        if (activeOnly)
            filtered = filtered.Where(t => t.IsActive);

        var totalCount = filtered.Count();

        var items = filtered
            .OrderBy(t => t.StartDate)
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(t => t.TourDetails)
            .ThenInclude(td => td.City)
            .ThenInclude(c => c.Country)
            .Include(t => t.TourDetails)
            .ThenInclude(td => td.Hotel)
            .AsSplitQuery()
            .ToList();

        return (items, totalCount);
    }

    public (IEnumerable<Tour> Items, int TotalCount) SearchTours(
        string? query, string? region, decimal? maxPrice, int? minDays, int? maxDays,
        int? month, double? minRating, string? sortBy, int page, int pageSize)
    {
        var filtered = _context.Tours.AsNoTracking().Where(t => t.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
        {
            filtered = filtered.Where(t =>
                t.Title.Contains(query) ||
                t.TourDetails.Any(td => td.City.Name.Contains(query) || td.City.Country.Name.Contains(query)));
        }

        if (!string.IsNullOrWhiteSpace(region))
        {
            filtered = filtered.Where(t => t.TourDetails.Any(td => td.City.Country.Name == region));
        }

        if (maxPrice.HasValue)
        {
            filtered = filtered.Where(t => t.Price <= maxPrice.Value);
        }

        if (minDays.HasValue)
        {
            filtered = filtered.Where(t => EF.Functions.DateDiffDay(t.StartDate, t.EndDate) >= minDays.Value);
        }

        if (maxDays.HasValue)
        {
            filtered = filtered.Where(t => EF.Functions.DateDiffDay(t.StartDate, t.EndDate) <= maxDays.Value);
        }

        if (month.HasValue)
        {
            filtered = filtered.Where(t => t.StartDate.Month == month.Value);
        }

        // Ratings aren't stored yet (see Home.razor's FakeRating) - this mirrors that exact
        // deterministic formula so "4.5+" etc. filters against the same value the UI displays.
        if (minRating.HasValue)
        {
            filtered = filtered.Where(t => 4.5 + t.Id % 5 * 0.1 >= minRating.Value);
        }

        var totalCount = filtered.Count();

        var ordered = sortBy switch
        {
            "price-asc" => filtered.OrderBy(t => t.Price),
            "price-desc" => filtered.OrderByDescending(t => t.Price),
            "duration" => filtered.OrderBy(t => EF.Functions.DateDiffDay(t.StartDate, t.EndDate)),
            "rating" => filtered.OrderByDescending(t => t.Id % 5),
            _ => filtered.OrderBy(t => t.StartDate)
        };

        var items = ordered
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(t => t.TourDetails)
            .ThenInclude(td => td.City)
            .ThenInclude(c => c.Country)
            .Include(t => t.TourDetails)
            .ThenInclude(td => td.Hotel)
            .AsSplitQuery()
            .ToList();

        return (items, totalCount);
    }
}
