using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class HotelServiceService : BaseService<TourAgency.Entities.Entities.HotelService>, IHotelServiceService
{
    public HotelServiceService(IUnitOfWork unitOfWork)
        : base(unitOfWork.HotelServiceRepository) { }
}
