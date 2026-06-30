using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities.Entities.Employee.Employee
{
    public class TravelAgent : Employee
    {
        public string Specialty { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = null!;
    }
}
