namespace TourAgency.Entities.Entities
{
    public sealed class TourDetails
    {
        public int Id { get; set; }
        public int Days { get; set; }
        public int Sequence { get; set; }

        public int TourId { get; set; }
        public Tour Tour { get; set; } = null!;
        public City City { get; set; } = null!;
        public Hotel? Hotel { get; set; }
    }
}
