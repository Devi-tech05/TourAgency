using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Responses.Common;
using TourAgency.Contracts.Responses.Customers;
using TourAgency.Contracts.Responses.Orders;

namespace TourAgency.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public sealed class CustomersController : ControllerBase
{
    private readonly ITouristService _touristService;
    private readonly IOrderService _orderService;

    public CustomersController(ITouristService touristService, IOrderService orderService)
    {
        _touristService = touristService;
        _orderService = orderService;
    }

    [HttpGet]
    public ActionResult<PagedResult<CustomerSummaryResponse>> GetCustomers(int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = _touristService.GetCustomers(page, pageSize);

        return Ok(new PagedResult<CustomerSummaryResponse>
        {
            Items = items.Select(t => new CustomerSummaryResponse
            {
                Id = t.Id,
                Name = $"{t.FirstName} {t.LastName}",
                Email = t.Contact.Email,
                Phone = t.Contact.Phone,
                OrderCount = t.Orders.Count(o => o.Status != OrderStatus.Cancelled),
                TotalSpent = t.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalPrice)
            }).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id:int}/orders")]
    public async Task<ActionResult<IEnumerable<OrderSummaryResponse>>> GetCustomerOrders(int id)
    {
        var orders = await _orderService.GetOrdersForTouristAsync(id);

        return Ok(orders.Select(o => new OrderSummaryResponse
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status,
            TotalPrice = o.TotalPrice,
            TravelerCount = o.TravelerCount,
            TourId = o.TourId,
            TourTitle = o.Tour.Title,
            StartDate = o.Tour.StartDate,
            EndDate = o.Tour.EndDate
        }));
    }
}
