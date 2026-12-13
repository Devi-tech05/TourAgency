using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;

namespace TourAgency.Contracts.Requests.Orders
{
    public record OrderRequest
    {
        public int TouristId { get; init; }
        public int? EmployeeId { get; init; }
        public int TourId { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public int TravelerCount { get; init; } = 1;
    }
}
