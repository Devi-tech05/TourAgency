using TourAgency.Entities.Enums;

namespace TourAgency.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }

    public int TouristId { get; set; }
    public Tourist Tourist { get; set; } = null!;

    public int TravelAgentId { get; set; }
    public TravelAgent TravelAgent { get; set; } = null!;

    public ICollection<OrderDetail> Details { get; set; } = null!;
}