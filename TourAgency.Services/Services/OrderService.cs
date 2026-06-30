using TourAgency.Entities.Entities;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.Services;

public class OrderService : BaseService<Order>, IOrderService
{
    public OrderService(IUnitOfWork unitOfWork)
        : base(unitOfWork.OrderRepository) { }
}
