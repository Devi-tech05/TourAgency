using TourAgency.Entities.Entities;
using TourAgency.Services.Models.Requests.Orders;

namespace TourAgency.Services.Interfaces.Services;

public interface IOrderService : IBaseService<Order>
{
    Order OrderTour(OrderRequest order);
    void CancelOrder(DeleteOrderRequest order);
}
