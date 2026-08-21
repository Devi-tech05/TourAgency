namespace TourAgency.Services.Models.Requests.Users
{
    public record LoginRequest : PasswordRequest
    {
        public required string Username { get; init; }
    }
}
