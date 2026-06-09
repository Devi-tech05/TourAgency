using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Logs;

namespace TourAgency.Entities
{
    public sealed class Tourist
    {
        public int Id { get; set; }
        // MaxLength(11) with fluent API configuration in DbContext
        public string PersonalId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime Dob { get; set; }
        public string ContactPhone { get; set; } = null!;
        public SystemColumns SystemColumns { get; set; } = null!;

        public ICollection<TouristTourLog> TourLogs { get; set; } = null!;
    }
}
