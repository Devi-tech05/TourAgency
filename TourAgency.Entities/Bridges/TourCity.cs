namespace TourAgency.Entities.Bridges
{
    public sealed class TourCity
    {
        public int TourId { get; set; }
        public int CityId { get; set; }
        public int DaysCount { get; set; }
        public int Order { get; set; }

        public Tour Tour { get; set; } = null!;
        public City City { get; set; } = null!;
    }
}
