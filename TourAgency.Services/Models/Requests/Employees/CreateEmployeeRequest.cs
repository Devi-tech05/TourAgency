using TourAgency.Entities.Enums;

namespace TourAgency.Services.Models.Requests.Employees
{
    public sealed record CreateEmployeeRequest
    {
        public required string Username { get; init; }
        public required string Password { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required char Gender { get; init; }
        public required string Specialty { get; init; }
        public string? Department { get; init; }
        public required string Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
    }
}
