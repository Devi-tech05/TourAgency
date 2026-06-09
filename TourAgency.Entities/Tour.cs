using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities
{
    public sealed class Tour
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        // MaxLength(5) with fluent API configuration in DbContext
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration => (EndDate - StartDate).Days;

        public decimal TotalPrice { get; set; }
        public SystemColumns SystemColumns { get; set; } = null!;

        public ICollection<City> Cities { get; set; } = null!;

    }
}
