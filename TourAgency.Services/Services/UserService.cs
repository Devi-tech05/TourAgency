using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services.DTOs.Users;
using TourAgency.Services.Services.RootServices;

namespace TourAgency.Services.Services;

public class UserService : BaseService<User>, IUserService
{
    public UserService(IUnitOfWork unitOfWork)
        : base(unitOfWork.UserRepository) { }

    public static int RegisterUser(UserRegisterDto user)
    {
        throw new NotImplementedException();
    }

    public static int ChangeProfile(UserChangeDto user)
    {
        throw new NotImplementedException();
    }

    public static int ChangePassword(UserPasswordDto user)
    {
        throw new NotImplementedException();
    }
}
