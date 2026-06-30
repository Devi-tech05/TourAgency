using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class HotelService : BaseService<Hotel>, IHotelService
{
    public HotelService(IUnitOfWork unitOfWork)
        : base(unitOfWork.HotelRepository) { }
}
