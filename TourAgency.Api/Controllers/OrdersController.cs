using Microsoft.AspNetCore.Mvc;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Orders;

namespace TourAgency.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public IActionResult Create(OrderRequest request)
    {
        var order = _orderService.OrderTour(request);
        return Ok(new { order.Id, order.Status, order.TotalPrice });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        _orderService.CancelOrder(new DeleteOrderRequest { Id = id });
        return NoContent();
    }
}
