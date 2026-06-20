using TourAgency.Entities.ComplexTypes;
using TourAgency.Entities.Entities;

namespace TourAgency.Entities;

public sealed class City
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public SystemColumns SystemColumns { get; set; } = null!;

    public Country Country { get; set; } = null!;
    public ICollection<Hotel> Hotels { get; set; } = null!;
}