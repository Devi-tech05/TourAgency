namespace TourAgency.Entities;

public sealed class TravelAgent : Employee
{
    public ICollection<Order> Orders { get; set; } = null!;
}