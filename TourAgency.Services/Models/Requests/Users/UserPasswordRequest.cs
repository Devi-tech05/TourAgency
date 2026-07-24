namespace TourAgency.Services.Models.Requests.Users
{
    public record UserPasswordRequest
    {
        // Plain-text password coming from the client. Hashing happens in the service, never here.
        public required string Password { get; init; }
    }
}
