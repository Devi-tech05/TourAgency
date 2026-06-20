using TourAgency.Entities.Entities;

namespace TourAgency.Entities.Bridges
{
    public sealed class TourDetails
    {
        public int Id { get; set; }
        public int Days { get; set; }
        public int Sequence { get; set; }

        public City City { get; set; } = null!;
        public Hotel? Hotel { get; set; }
    }
}
