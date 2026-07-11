using TourAgency.Entities.Builders;
using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services.DTOs;

namespace TourAgency.Services.Services;

public class TourService : BaseService<Tour>, ITourService
{
    private readonly IUnitOfWork _unitOfWork;
    public TourService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TourRepository) 
    {
        _unitOfWork = unitOfWork;
    }

    public int SearchTours(string destination, DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public int CreateTour(Tour tour) // კომპლექსურია
    {
        throw new NotImplementedException();
    }

    public int DeleteTour(int id) 
    { 
        throw new NotImplementedException(); 
    }

    public int GetTourDetails(int id)
    {
        throw new NotImplementedException();
    }

    public int GetTouringHistory(int touristId)
    {
        throw new NotImplementedException();
    }

    public async Task<Tour> CreateTourAsAsync(CreateTourRequest request)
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
    }
}
