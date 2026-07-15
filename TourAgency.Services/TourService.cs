using TourAgency.Entities.Builders;
using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Tours;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class TourService : BaseService<Tour>, ITourService
{
    private readonly IUnitOfWork _unitOfWork;
    public TourService(IUnitOfWork? unitOfWork)
        : base(unitOfWork?.TourRepository) 
    {
        _unitOfWork = unitOfWork;
    }

    public static int SearchTours(string destination, DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public static int DeleteTour(int id) 
    { 
        throw new NotImplementedException(); 
    }

    public static int GetTourDetails(int id)
    {
        throw new NotImplementedException();
    }

    public static int GetTouringHistory(int touristId)
    {
        throw new NotImplementedException();
    }

    public Tour CreateTour(CreateTourRequest request)
    {
        var tourBuilder = CreateOrChangeTour(request);
        return tourBuilder.Build();
    }

    public Tour ChangeTour(ChangeTourRequest request)
    {
        var tour = _unitOfWork.TourRepository.GetById(request.Id);
        if (tour is null)
            throw new InvalidOperationException($"Tour with id {request.Id} was not found.");

        tour.TourDetails.Clear();

        var tourBuilder = CreateOrChangeTour(request);

        return tourBuilder.Build();
    }

    private ITourBuilder CreateOrChangeTour(CreateTourRequest request, Tour? tour = null)
    {
        var tourBuilder = new TourBuilder(tour)
            .SetCode(request.Code)
            .SetTitle(request.Title)
            .SetDescription(request.Description)
            .SetDates(request.StartDate, request.EndDate)
            .SetPrice(request.Price);
        foreach (var detailRequest in request.Details)
        {
            var city = _unitOfWork.CityRepository.GetById(detailRequest.City.Id);
            var hotel = detailRequest.Hotel != null
                ? _unitOfWork.HotelRepository.GetById(detailRequest.Hotel.Id)
                : null;
            tourBuilder.AddDetail(
                detailRequest.Days,
                detailRequest.Sequence,
                city!,
                hotel
            );
        }

        return tourBuilder;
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

    /*public async Task<Tour> CreateTourAsAsync(CreateTourRequest request)
    {
        var tourBuilder = new TourBuilder()
            .SetCode(request.Code)
            .SetTitle(request.Title)
            .SetDescription(request.Description)
            .SetDates(request.StartDate, request.EndDate)
            .SetPrice(request.Price);

        foreach (var detailRequest in request.Details)
        {
            var city = await _unitOfWork.CityRepository.GetByIdAsync(detailRequest.City.Id);
            var hotel = detailRequest.Hotel != null
                ? await _unitOfWork.HotelRepository.GetByIdAsync(detailRequest.Hotel.Id)
                : null;

            tourBuilder.AddDetail(
                detailRequest.Days,
                detailRequest.Sequence,
                city!,
                hotel
            );
        }

        return tourBuilder.Build();
    }*/
}
