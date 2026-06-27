namespace TourAgency.Entities.Bridges
{
    public sealed class TourDetails
    {
        public string? ImageUrl { get; set; }
        public int DaysCount { get; set; }
        public int Order { get; set; }

        public Tour Tour { get; set; } = null!;
        public City City { get; set; } = null!;
        public Hotel? Hotel { get; set; }
    }
}
