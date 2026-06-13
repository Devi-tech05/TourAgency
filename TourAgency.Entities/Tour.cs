using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities;

public sealed class Tour
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    //todo: Add enum for tour status (available, sold out, cancelled)

    public ICollection<TourDetail> TourDetails { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = null!; // პრობლრმა აქ
    public Administrator Administrator { get; set; } = null!;

    public SystemColumns SystemColumns { get; set; } = null!;
}