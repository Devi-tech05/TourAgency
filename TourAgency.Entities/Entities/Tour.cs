using TourAgency.Entities.Bridges;
using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities.Entities;

public sealed class Tour
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }

    public ICollection<TourDetails> TourDetails { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = null!; // პრობლრმა აქ

    public SystemColumns SystemColumns { get; set; } = null!;

    //public int Duration => (EndDate - StartDate).Days; //Optional

}