using TourAgency.Entities.Entities;

namespace TourAgency.Entities.Logs
{
    public sealed class TouristTourLog
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public int TourId { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public Tourist Tourist { get; set; } = null!;
        public Tour Tour { get; set; } = null!;
    }
}