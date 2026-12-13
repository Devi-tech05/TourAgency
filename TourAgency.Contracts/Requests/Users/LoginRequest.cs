namespace TourAgency.Contracts.Requests.Users
{
    public record LoginRequest : PasswordRequest
    {
        public required string Username { get; init; }
    }
}
