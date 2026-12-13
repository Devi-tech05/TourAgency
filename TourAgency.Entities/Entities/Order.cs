using TourAgency.Entities.Entities.Employee;
using TourAgency.Entities.Enums;

namespace TourAgency.Entities.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public int TravelerCount { get; set; }
    public OrderStatus Status { get; set; }

    public Tourist Tourist { get; set; } = null!;
    public TravelAgent? TravelAgent { get; set; }

    public int TourId { get; set; }
    public Tour Tour { get; set; } = null!;
}