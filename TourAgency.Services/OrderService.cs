using TourAgency.Entities.Entities;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Orders;
using TourAgency.Services.RootServices;

namespace TourAgency.Services;

public class OrderService : BaseService<Order>, IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
        : base(unitOfWork.OrderRepository)
    {
        _unitOfWork = unitOfWork;
    }

    public Order OrderTour(OrderRequest order)
    {
        if (order.TravelerCount < 1)
            throw new InvalidOperationException("Traveler count must be at least 1.");

        var tourist = _unitOfWork.TouristRepository.GetById(order.TouristId)
            ?? throw new InvalidOperationException($"Tourist with id {order.TouristId} was not found.");

        var travelAgent = order.EmployeeId.HasValue
            ? _unitOfWork.TravelAgentRepository.GetById(order.EmployeeId.Value)
                ?? throw new InvalidOperationException($"Travel agent with id {order.EmployeeId} was not found.")
            : null;

        var tour = _unitOfWork.TourRepository.GetById(order.TourId)
            ?? throw new InvalidOperationException($"Tour with id {order.TourId} was not found.");

        var newOrder = new Order
        {
            OrderDate = DateTime.UtcNow,
            TotalPrice = tour.Price * order.TravelerCount,
            TravelerCount = order.TravelerCount,
            Status = OrderStatus.Pending,
            Tourist = tourist,
            TravelAgent = travelAgent,
            TourId = tour.Id,
            Tour = tour
        };

        _unitOfWork.OrderRepository.Add(newOrder);
        _unitOfWork.SaveChanges();

        return newOrder;
    }

    public void CancelOrder(DeleteOrderRequest order)
    {
        var existingOrder = _unitOfWork.OrderRepository.GetById(order.Id)
            ?? throw new InvalidOperationException($"Order with id {order.Id} was not found.");

        if (existingOrder.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException($"Order with id {order.Id} is already cancelled.");

        if (existingOrder.Status == OrderStatus.Completed)
            throw new InvalidOperationException($"Order with id {order.Id} is completed and cannot be cancelled.");

        existingOrder.Status = OrderStatus.Cancelled;

        _unitOfWork.OrderRepository.Update(existingOrder);
        _unitOfWork.SaveChanges();
    }

    public async Task<IEnumerable<Order>> GetOrdersForTouristAsync(int touristId) =>
        await _unitOfWork.OrderRepository.GetByTouristIdAsync(touristId);
}
