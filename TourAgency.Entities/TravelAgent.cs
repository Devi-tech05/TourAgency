using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities
{
    public class TravelAgent : Employee
    {
        public string Specialty { get; set; } = null!;

        public ICollection<Order> Orders { get; set; } = null!;
    }
}
