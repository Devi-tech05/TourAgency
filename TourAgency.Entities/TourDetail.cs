namespace TourAgency.Entities;

public sealed class TourDetail
{
    public int Id { get; set; }
    public byte Days { get; set; }
    public byte Sequence { get; set; }
    public string? Description { get; set; }

    public Tour Tour { get; set; } = null!;
    public City City { get; set; } = null!;
    public Hotel? Hotel { get; set; }
}