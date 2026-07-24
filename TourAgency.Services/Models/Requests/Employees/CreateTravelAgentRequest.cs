using TourAgency.Entities.Enums;

namespace TourAgency.Services.Models.Requests.Employees
{
    public sealed record CreateTravelAgentRequest
    {
        public string FirstName { get; init; } = null!;
        public string LastName { get; init; } = null!;
        public string Email { get; init; } = null!;
        public Role Role { get; init; }
    }
}
