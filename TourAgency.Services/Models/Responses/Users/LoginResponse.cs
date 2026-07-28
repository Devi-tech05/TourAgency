namespace TourAgency.Services.Models.Responses.Users;

public sealed class LoginResponse
{
    public string Token { get; set; } = null!;
    public string Role { get; set; } = null!;
}
