using TourAgency.Entities.Enums;

namespace TourAgency.Contracts.Responses.Orders;

public sealed class OrderSummaryResponse
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
    public int TravelerCount { get; set; }

    public int TourId { get; set; }
    public string TourTitle { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
