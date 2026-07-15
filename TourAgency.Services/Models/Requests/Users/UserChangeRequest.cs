namespace TourAgency.Services.Models.Requests.Users
{
    public record UserChangeRequest
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string PersonalId { get; init; }
        public DateTime DoB { get; init; }
        public required string Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
        public string? ImageUrl { get; init; }
    }
}
