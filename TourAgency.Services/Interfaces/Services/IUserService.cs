using TourAgency.Entities.Entities;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Services.Interfaces.Services;

public interface IUserService : IBaseService<User>
{
    /// <summary>Creates a new user account and returns its Id.</summary>
    Task<int> RegisterAsync(UserRegisterRequest request);

    /// <summary>Verifies the credentials. Returns the user when valid, otherwise null.</summary>
    Task<User?> AuthenticateAsync(UserLoginRequest request);

    /// <summary>Replaces the password of the given user with a freshly hashed one.</summary>
    Task ChangePasswordAsync(int userId, UserPasswordRequest request);

    /// <summary>Updates the profile that belongs to the given user.</summary>
    Task ChangeProfileAsync(int userId, UserChangeRequest request);
}
