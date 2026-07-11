using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Services.DTOs.Orders;
using TourAgency.Services.Services.RootServices;

namespace TourAgency.Services.Services;

public class OrderService : BaseService<Order>, IOrderService
{
    public OrderService(IUnitOfWork unitOfWork)
        : base(unitOfWork.OrderRepository) { }

    public static int OrderTour(OrderDto order)
    {
        throw new NotImplementedException();
    }

    public static int CancelOrder(DeleteOrderDro order)
    {
        throw new NotImplementedException();
    }
}
