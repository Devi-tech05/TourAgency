using TourAgency.Entities.Entities;
using TourAgency.Entities.Enums;
using TourAgency.Services.Models.Requests.Employees;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Services.Interfaces.Services;

public interface IUserService : IBaseService<User>
{
    Task<Role> GetRoleAsync(int userId);

    Task<int> RegisterAsync(RegisterRequest request);
    
    Task<int> RegisterTravelAgentAsync(CreateTravelAgentRequest request);

    Task<User?> AuthenticateAsync(LoginRequest request);

    Task ChangePasswordAsync(int userId, PasswordRequest request);

    Task ChangeProfileAsync(int userId, UserChangeRequest request);
}
