using TourAgency.Entities.Entities;
using TourAgency.Entities.Enums;
using TourAgency.Contracts.Requests.Employees;
using TourAgency.Contracts.Requests.Users;

namespace TourAgency.Services.Interfaces.Services;

public interface IUserService : IBaseService<User>
{
    Task<(Role Role, string Email, string FirstName)> GetRoleAndEmailAsync(int userId);

    Task<(string FirstName, string LastName, string Email, string? Phone, string? Address, string? PersonalId, DateTime? DoB)> GetProfileAsync(int userId);

    Task<int> RegisterAsync(RegisterRequest request);

    Task<int> RegisterEmployeeAsync(CreateEmployeeRequest request, string role);

    Task<User?> AuthenticateAsync(LoginRequest request);

    Task ChangePasswordAsync(int userId, PasswordRequest request);

    Task ChangeProfileAsync(int userId, UserProfileRequest request);
}
