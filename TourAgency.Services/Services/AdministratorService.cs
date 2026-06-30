using TourAgency.Entities.Entities.Employee;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class AdministratorService : BaseService<Administrator>, IAdministratorService
{
    public AdministratorService(IUnitOfWork unitOfWork)
        : base(unitOfWork.AdministratorRepository) { }
}
