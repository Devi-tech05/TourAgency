using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities;

public sealed class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string IsoName { get; set; } = null!;
    public byte[] Flag { get; set; } = null!;
    public SystemColumns SystemColumns { get; set; } = null!;

    public ICollection<City> Cities { get; set; } = null!;
}