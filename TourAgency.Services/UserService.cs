using System.Security.Cryptography;
using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Employees;
using TourAgency.Contracts.Requests.Users;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class UserService : BaseService<User>, IUserService
{
    // PBKDF2 layout stored in the binary(64) column: [16-byte salt][48-byte hash] = 64 bytes.
    private const int SaltSize = 16;
    private const int HashSize = 48;
    private const int Iterations = 100_000;

    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
        : base(unitOfWork.UserRepository)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(Role Role, string Email, string FirstName)> GetRoleAndEmailAsync(int userId)
    {
        var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(userId);
        if (employee is not null)
            return (employee.Role, employee.Contact.Email, employee.FirstName);

        var tourist = await _unitOfWork.TouristRepository.GetByIdAsync(userId);
        if (tourist is not null)
            return (Role.Tourist, tourist.Contact.Email, tourist.FirstName);

        throw new InvalidOperationException($"User with ID '{userId}' does not have an associated role.");
    }

    public async Task<(string FirstName, string LastName, string Email, string? Phone, string? Address, string? PersonalId, DateTime? DoB)> GetProfileAsync(int userId)
    {
        var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(userId);
        if (employee is not null)
            return (employee.FirstName, employee.LastName, employee.Contact.Email, employee.Contact.Phone, employee.Contact.Address, null, null);

        var tourist = await _unitOfWork.TouristRepository.GetByIdAsync(userId);
        if (tourist is not null)
            return (tourist.FirstName, tourist.LastName, tourist.Contact.Email, tourist.Contact.Phone, tourist.Contact.Address, tourist.PersonalId, tourist.DoB);

        throw new InvalidOperationException($"User with ID '{userId}' does not have an associated profile.");
    }

    public async Task<int> RegisterAsync(RegisterRequest request)
    {
        if (request.DoB == default)
            throw new InvalidOperationException("Date of birth is required.");

        var existing = await _unitOfWork.UserRepository.QuaryAsync(u => u.Username == request.Username);
        if (existing.Any())
            throw new InvalidOperationException($"Username '{request.Username}' is already taken.");

        var existingPersonalId = await _unitOfWork.TouristRepository.QuaryAsync(t => t.PersonalId == request.PersonalId);
        if (existingPersonalId.Any())
            throw new InvalidOperationException($"Personal ID '{request.PersonalId}' is already registered.");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = HashPassword(request.Password),
            SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false }
        };

        var tourist = new Tourist
        {
            User = user, // shares User's Id as its own primary key once saved
            FirstName = request.FirstName,
            LastName = request.LastName,
            PersonalId = request.PersonalId,
            DoB = request.DoB,
            Contact = new ContactInfo
            {
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address
            },
            SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false }
        };

        await _unitOfWork.UserRepository.AddAsync(user);
        await _unitOfWork.TouristRepository.AddAsync(tourist);
        await _unitOfWork.SaveChangesAsync();

        return user.Id;
    }

    public async Task<int> RegisterEmployeeAsync(CreateEmployeeRequest request, string role)
    {
        var existing = await _unitOfWork.UserRepository.QuaryAsync(u => u.Username == request.Username);
        if (existing.Any())
            throw new InvalidOperationException($"Username '{request.Username}' is already taken.");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = HashPassword(request.Password),
            SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false }
        };

        await _unitOfWork.UserRepository.AddAsync(user);

        if (role == "Admin")
        {
            var employee = new Administrator
            {
                User = user,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender,
                Department = request.Department!,
                Role = Role.Administrator,
                Status = EmployeeStatus.Active,
                Contact = new ContactInfo
                {
                    Email = request.Email,
                    Phone = request.Phone,
                    Address = request.Address
                },
                SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false }
            };

            await _unitOfWork.EmployeeRepository.AddAsync(employee);
        }
        else
        {
            var employee = new TravelAgent
            {
                User = user,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender,
                Specialty = request.Specialty,
                Role = Role.TravelAgent,
                Status = EmployeeStatus.Active,
                Contact = new ContactInfo
                {
                    Email = request.Email,
                    Phone = request.Phone,
                    Address = request.Address
                },
                SystemColumns = new SystemColumns { CreateDate = DateTime.UtcNow, IsDeleted = false }
            };

            await _unitOfWork.EmployeeRepository.AddAsync(employee);
        }

        await _unitOfWork.SaveChangesAsync();

        return user.Id;
    }

    public async Task<User?> AuthenticateAsync(LoginRequest request)
    {
        var matches = await _unitOfWork.UserRepository.QuaryAsync(u => u.Username == request.Username);
        var user = matches.FirstOrDefault();

        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
            return null;

        return user;
    }

    public async Task ChangePasswordAsync(int userId, PasswordRequest request)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(userId)
                   ?? throw new KeyNotFoundException($"User '{userId}' was not found.");

        user.PasswordHash = HashPassword(request.Password);
        if (user.SystemColumns is not null)
            user.SystemColumns.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.UserRepository.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ChangeProfileAsync(int userId, UserProfileRequest request)
    {
        var tourist = await _unitOfWork.TouristRepository.GetByIdAsync(userId)
                      ?? throw new KeyNotFoundException($"Tourist profile for user '{userId}' was not found.");

        tourist.FirstName = request.FirstName;
        tourist.LastName = request.LastName;
        tourist.PersonalId = request.PersonalId;
        tourist.DoB = request.DoB;
        tourist.Contact = new ContactInfo
        {
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address
        };
        tourist.SystemColumns.UpdateDate = DateTime.UtcNow;

        await _unitOfWork.TouristRepository.UpdateAsync(tourist);
        await _unitOfWork.SaveChangesAsync();
    }

    private static byte[] HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        var result = new byte[SaltSize + HashSize];

        Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
        Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);
        
        return result;
    }

    private static bool VerifyPassword(string password, byte[] storedHash)
    {
        if (storedHash is null || storedHash.Length != SaltSize + HashSize)
            return false;

        var salt = storedHash[..SaltSize];
        var expected = storedHash[SaltSize..];
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
