using TourAgency.Entities.Entities;
using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;

namespace TourAgency.Services.Services.DTOs.Orders
{
    public class OrderDto
    {
        public int TouristId { get; set; }
        public int EmployeeId { get; set; }
        public int TourId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
