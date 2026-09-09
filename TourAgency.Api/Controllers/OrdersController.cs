using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Orders;
using TourAgency.Contracts.Responses.Orders;

namespace TourAgency.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public ActionResult<OrderResponse> Create(OrderRequest request)
    {
        try
        {
            var order = _orderService.OrderTour(request);
            return Ok(new OrderResponse { Id = order.Id, Status = order.Status, TotalPrice = order.TotalPrice });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        try
        {
            _orderService.CancelOrder(new DeleteOrderRequest { Id = id });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
