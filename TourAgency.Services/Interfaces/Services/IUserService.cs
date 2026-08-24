using TourAgency.Entities.Entities;
using TourAgency.Entities.Enums;
using TourAgency.Services.Models.Requests.Employees;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Services.Interfaces.Services;

public interface IUserService : IBaseService<User>
{
    Task<(Role Role, string Email, string FirstName)> GetRoleAndEmailAsync(int userId);

    Task<int> RegisterAsync(RegisterRequest request);

    Task<int> RegisterEmployeeAsync(CreateEmployeeRequest request, string role);

    Task<User?> AuthenticateAsync(LoginRequest request);

    Task ChangePasswordAsync(int userId, PasswordRequest request);

    Task ChangeProfileAsync(int userId, UserChangeRequest request);
}
