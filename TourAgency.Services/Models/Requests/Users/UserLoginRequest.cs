namespace TourAgency.Services.Models.Requests.Users
{
    public record UserLoginRequest : UserPasswordRequest
    {
        public required string Username { get; init; }
    }
}
