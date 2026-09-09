using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Logs;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Tours;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class TourService : BaseService<Tour>, ITourService
{
    private readonly IUnitOfWork _unitOfWork;
    public TourService(IUnitOfWork? unitOfWork)
        : base(unitOfWork!.TourRepository) 
    {
        _unitOfWork = unitOfWork;
    }

    public IEnumerable<Tour> SearchTours(string destination, DateTime? startDate, DateTime? endDate)
    {
        if (string.IsNullOrWhiteSpace(destination))
            throw new ArgumentException("Destination cannot be null or empty.", nameof(destination));

        var tours = _unitOfWork.TourRepository.Quary(t => t.IsActive);

        if (startDate != null)
            tours = tours.Where(t => t.StartDate >= startDate);

        if (endDate != null)
            tours = tours.Where(t => t.EndDate <= endDate);

        tours = tours.Where(t => t.TourDetails.Any(td =>
            td.City.Name.Contains(destination)
            || td.City.Country.Name.Contains(destination)));

        return [.. tours];
    }

    public async Task<IEnumerable<Tour>> SearchToursAsync(string destination, DateTime? startDate, DateTime? endDate)
    {
        if (string.IsNullOrWhiteSpace(destination))
            throw new ArgumentException("Destination cannot be null or empty.", nameof(destination));

        var tours = await _unitOfWork.TourRepository.QuaryAsync(t => t.IsActive);

        if (startDate != null)
            tours = tours.Where(t => t.StartDate >= startDate);

        if (endDate != null)
            tours = tours.Where(t => t.EndDate <= endDate);

        tours = tours.Where(t => t.TourDetails.Any(td =>
            td.City.Name.Contains(destination)
            || td.City.Country.Name.Contains(destination)));

        return [.. tours];
    }

    public IEnumerable<TourDetails> GetTourDetails(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Tour ID must be greater than zero.", nameof(id));

        var tourExists = _unitOfWork.TourRepository.GetById(id) is not null;
        if (!tourExists)
            throw new InvalidOperationException($"Tour with id {id} was not found.");

        return [.. _unitOfWork.TourDetailsRepository.Quary(td => td.TourId == id)];
    }

    public async Task<IEnumerable<TourDetails>> GetTourDetailsAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Tour ID must be greater than zero.", nameof(id));

        var tourExists = await _unitOfWork.TourRepository.GetByIdAsync(id) is not null;
        if (!tourExists)
            throw new InvalidOperationException($"Tour with id {id} was not found.");

        return [.. await _unitOfWork.TourDetailsRepository.QuaryAsync(td => td.TourId == id)];
    }

    public IEnumerable<TouristTourLog> GetTouringHistory(int touristId)
    {
        if (touristId <= 0)
            throw new ArgumentException("Tourist ID must be greater than zero.", nameof(touristId));

        var touristExists = _unitOfWork.TouristRepository.GetById(touristId) is not null;
        if (!touristExists)
            throw new InvalidOperationException($"Tourist with id {touristId} was not found.");

        return [.. _unitOfWork.TouristTourLogRepository.Quary(tl => tl.TouristId == touristId)];
    }

    public async Task<IEnumerable<TouristTourLog>> GetTouringHistoryAsync(int touristId)
    {
        if (touristId <= 0)
            throw new ArgumentException("Tourist ID must be greater than zero.", nameof(touristId));
        
        var touristExists = await _unitOfWork.TouristRepository.GetByIdAsync(touristId) is not null;
        if (!touristExists)
            throw new InvalidOperationException($"Tourist with id {touristId} was not found.");

        return [.. await _unitOfWork.TouristTourLogRepository.QuaryAsync(tl => tl.TouristId == touristId)];
    }

    public Tour CreateTour(CreateTourRequest request)
    {
        var tour = new Tour
        {
            IsActive = true,
            TourDetails = new List<TourDetails>(),
            Orders = new List<Order>(),
            SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false }
        };

        MapRequestToTour(request, tour);
        Validate(tour);

        _unitOfWork.TourRepository.Add(tour);
        _unitOfWork.SaveChanges();
        return tour;
    }

    public Tour ChangeTour(ChangeTourRequest request)
    {
        var tour = _unitOfWork.TourRepository.GetById(request.Id);
        if (tour is null)
            throw new InvalidOperationException($"Tour with id {request.Id} was not found.");

        tour.TourDetails.Clear();

        MapRequestToTour(request, tour);
        Validate(tour);

        _unitOfWork.TourRepository.Update(tour);
        _unitOfWork.SaveChanges();
        return tour;
    }

    public void DeactivateTour(int id)
    {
        var tour = _unitOfWork.TourRepository.GetById(id);
        if (tour is null)
            throw new InvalidOperationException($"Tour with id {id} was not found.");

        tour.IsActive = false;
        _unitOfWork.SaveChanges();
    }

    public void ActivateTour(int id)
    {
        var tour = _unitOfWork.TourRepository.GetById(id);
        if (tour is null)
            throw new InvalidOperationException($"Tour with id {id} was not found.");

        tour.IsActive = true;
        _unitOfWork.SaveChanges();
    }

    private static void Validate(Tour tour)
    {
        if (string.IsNullOrWhiteSpace(tour.Code))
            throw new InvalidOperationException("Tour code is required.");
        if (string.IsNullOrWhiteSpace(tour.Title))
            throw new InvalidOperationException("Tour title is required.");
        if (tour.EndDate < tour.StartDate)
            throw new InvalidOperationException("End date must be after start date.");
        if (tour.TourDetails.Count == 0)
            throw new InvalidOperationException("Tour must have at least one detail (city/day).");
    }

    private void MapRequestToTour(CreateTourRequest request, Tour tour)
    {
        tour.Code = request.Code;
        tour.Title = request.Title;
        tour.Description = request.Description;
        tour.StartDate = request.StartDate;
        tour.EndDate = request.EndDate;
        tour.Price = request.Price;

        foreach (var detailRequest in request.Details)
        {
            var city = _unitOfWork.CityRepository.GetById(detailRequest.CityId);
            if (city is null)
                throw new InvalidOperationException("City is required for each tour detail.");

            var hotel = detailRequest.HotelId is int hotelId
                ? _unitOfWork.HotelRepository.GetById(hotelId)
                : null;

            tour.TourDetails.Add(new TourDetails
            {
                Days = detailRequest.Days,
                Sequence = detailRequest.Sequence,
                City = city,
                Hotel = hotel,
                Tour = tour
            });
        }
    }

    public (IEnumerable<Tour> Items, int TotalCount) GetTours(bool activeOnly, int page, int pageSize) =>
        _unitOfWork.TourRepository.GetToursWithDetails(activeOnly, page, pageSize);

    public (IEnumerable<Tour> Items, int TotalCount) SearchToursPaged(
        string? query, string? region, decimal? maxPrice, int? minDays, int? maxDays,
        int? month, double? minRating, string? sortBy, int page, int pageSize) =>
        _unitOfWork.TourRepository.SearchTours(query, region, maxPrice, minDays, maxDays, month, minRating, sortBy, page, pageSize);
}
