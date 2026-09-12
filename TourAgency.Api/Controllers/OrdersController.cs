using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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

    [HttpGet("mine")]
    public async Task<ActionResult<IEnumerable<OrderSummaryResponse>>> GetMine()
    {
        var touristId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var orders = await _orderService.GetOrdersForTouristAsync(touristId);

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

    [HttpPost]
    [Authorize(Roles = "Tourist")]
    public ActionResult<OrderResponse> Create(OrderRequest request)
    {
        try
        {
            var order = _orderService.OrderTour(request);
            return Ok(new OrderResponse { Id = order.Id, Status = order.Status, TotalPrice = order.TotalPrice, TravelerCount = order.TravelerCount });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrator")]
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
