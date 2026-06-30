using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class UserService : BaseService<User>, IUserService
{
    public UserService(IUnitOfWork unitOfWork)
        : base(unitOfWork.UserRepository) { }
}
