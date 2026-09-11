using TourAgency.Entities.Enums;

namespace TourAgency.Contracts.Responses.Orders;

public sealed class OrderResponse
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
    public int TravelerCount { get; set; }
}
