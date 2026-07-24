using TourAgency.Entities.Entities;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Services.Interfaces.Services;

public interface IUserService : IBaseService<User>
{
    Task<int> RegisterAsync(UserRegisterRequest request);

    Task<User?> AuthenticateAsync(UserLoginRequest request);

    Task ChangePasswordAsync(int userId, UserPasswordRequest request);

    Task ChangeProfileAsync(int userId, UserChangeRequest request);
}
