using TourAgency.Entities.Entities;
using TourAgency.Contracts.Requests.Orders;

namespace TourAgency.Services.Interfaces.Services;

public interface IOrderService : IBaseService<Order>
{
    Order OrderTour(OrderRequest order);
    void CancelOrder(DeleteOrderRequest order);
    Task<IEnumerable<Order>> GetOrdersForTouristAsync(int touristId);
}
