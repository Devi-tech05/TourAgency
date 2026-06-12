using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities;

public sealed class Tour
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    //public int Duration => (EndDate - StartDate).Days; //Optional

    public decimal TotalPrice { get; set; }
    public SystemColumns SystemColumns { get; set; } = null!;

    public ICollection<City> Cities { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = null!;

}