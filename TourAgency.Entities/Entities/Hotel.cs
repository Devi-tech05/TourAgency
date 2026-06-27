using TourAgency.Entities.ComplexTypes;

namespace TourAgency.Entities.Entities;

public sealed class Hotel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public byte Star { get; set; }
    public decimal PricePerNight { get; set; }
    public SystemColumns SystemColumns { get; set; } = null!;

    public City City { get; set; } = null!;
    public ICollection<HotelService> Services { get; set; } = null!;
}