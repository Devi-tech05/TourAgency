using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests;
using TourAgency.Services.Models.Users;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class UserService : BaseService<User>, IUserService
{
    public UserService(IUnitOfWork unitOfWork)
        : base(unitOfWork.UserRepository) { }

    public static int RegisterUser(UserRegisterRequest user)
    {
        throw new NotImplementedException();
    }

    public static int ChangeProfile(UserChangeDto user)
    {
        throw new NotImplementedException();
    }

    public static int ChangePassword(UserPasswordDto user)//Todo: Change Dto to Models
    {
        throw new NotImplementedException();
    }
}
