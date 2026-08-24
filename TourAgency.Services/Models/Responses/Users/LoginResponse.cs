namespace TourAgency.Services.Models.Responses.Users;

public sealed class LoginResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = null!;
    public string FirstName { get; set; } = string.Empty;
}
