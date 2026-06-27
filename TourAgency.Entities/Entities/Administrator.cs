using TourAgency.Entities.Entities;

namespace TourAgency.Entities
{
    public sealed class Administrator : Employee
    {
        public string Department { get; set; } = null!;
    }
}
