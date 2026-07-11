using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class UserService : BaseService<User>, IUserService
{
    public UserService(IUnitOfWork unitOfWork)
        : base(unitOfWork.UserRepository) { }

    //Todo: exchange Entities to DTOs as parameters and return types
    public int RegisterUser(User user)
    {
        throw new NotImplementedException();
    }

    public int ChangeProfile(User user)
    {
        throw new NotImplementedException();
    }

    public int ChangePassword(User user)
    {
        throw new NotImplementedException();
    }

}
