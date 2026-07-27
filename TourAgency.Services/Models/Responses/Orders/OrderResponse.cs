using TourAgency.Entities.Enums;

namespace TourAgency.Services.Models.Responses.Orders;

public sealed class OrderResponse
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
}
