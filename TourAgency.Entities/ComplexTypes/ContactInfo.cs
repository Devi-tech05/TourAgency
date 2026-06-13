namespace TourAgency.Entities.ComplexTypes;

public sealed class ContactInfo
{
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
}