using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities
{
    public abstract class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public Status Status { get; set; }
        public ContactInfo Contact { get; set; } = null!;
        public SystemColumns SystemColumns { get; set; } = null!;
    }

    public enum Status
    {
        Pending = 0,
        Active = 1,
        Inactive = 2,
        Suspended = 3,
        Locked = 4,
        Deleted = 5
    }
}
