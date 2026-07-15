using TourAgency.Services.Models.Users;

namespace TourAgency.Services.Models.Requests;

//Todo: Change into Records
public sealed class UserRegisterRequest : UserLoginRequest
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PersonalId { get; set; }
    public DateTime DoB { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
}
