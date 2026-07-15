using TourAgency.Entities.Enums;

namespace TourAgency.Services.Models.Employees
{
    public sealed class CreateTravelAgentRequest
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Role Role { get; set; }
    }
}
