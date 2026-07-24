using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Logs;

namespace TourAgency.Entities.Entities
{
    public sealed class Tourist
    {
        public int Id { get; set; } // same value as the owning User's Id
        public User User { get; set; } = null!;
        public string PersonalId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DoB { get; set; }
        public ContactInfo Contact { get; set; } = null!;
        public SystemColumns SystemColumns { get; set; } = null!;

        public ICollection<TouristTourLog> TourLogs { get; set; } = null!;
        public ICollection<Order> Orders { get; set; } = null!;
    }
}
