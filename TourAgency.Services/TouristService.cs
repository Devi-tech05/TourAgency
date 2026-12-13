using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class TouristService : BaseService<Tourist>, ITouristService
{
    private readonly IUnitOfWork _unitOfWork;

    public TouristService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TouristRepository)
    {
        _unitOfWork = unitOfWork;
    }

    public (IEnumerable<Tourist> Items, int TotalCount) GetCustomers(int page, int pageSize) =>
        _unitOfWork.TouristRepository.GetTouristsWithOrders(page, pageSize);
}
