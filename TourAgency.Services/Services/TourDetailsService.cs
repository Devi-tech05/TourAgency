using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class TourDetailsService : BaseService<TourDetails>, ITourDetailsService
{
    public TourDetailsService(IUnitOfWork unitOfWork)
        : base(unitOfWork.TourDetailsRepository) { }
}
