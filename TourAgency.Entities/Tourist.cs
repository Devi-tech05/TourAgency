using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Logs;

namespace TourAgency.Entities
{
    public sealed class Tourist
    {
        public int Id { get; set; }
        public string PersonalId { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DoB { get; set; }
        // Todo: Move this to ComplexTypes with other contact info and use it in other entities
        public string ContactPhone { get; set; } = null!;
        public SystemColumns SystemColumns { get; set; } = null!;

        public ICollection<TouristTourLog> TourLogs { get; set; } = null!;
    }
}
