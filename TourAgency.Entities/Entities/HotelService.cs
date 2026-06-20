using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities.Entities;

public sealed class HotelService
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public SystemColumns SystemColumns { get; set; } = null!;

    public ICollection<Hotel> Hotels { get; set; } = null!;
}