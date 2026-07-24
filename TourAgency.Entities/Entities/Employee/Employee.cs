using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Enums;
using TourAgency.Entities.Entities;

namespace TourAgency.Entities.Entities.Employee
{
    public abstract class Employee
    {
        public int Id { get; set; } // same value as the owning User's Id
        public User User { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public char Gender { get; set; }
        public Role Role { get; set; }
        public EmployeeStatus Status { get; set; }
        public ContactInfo Contact { get; set; } = null!;
        public SystemColumns SystemColumns { get; set; } = null!;
    }
}
