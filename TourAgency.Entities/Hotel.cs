using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities
{
    public sealed class Hotel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public short Star { get; set; }
        public decimal PricePerNight { get; set; }
        public bool WithMeals { get; set; }
        public string ServiceDetails { get; set; } = null!;
        public SystemColumns SystemColumns { get; set; } = null!;

        public City City { get; set; } = null!;
    }
}
