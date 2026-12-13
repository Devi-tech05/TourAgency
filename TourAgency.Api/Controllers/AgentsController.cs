using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourAgency.Entities.Enums;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Responses.Common;
using TourAgency.Contracts.Responses.Agents;

namespace TourAgency.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public sealed class AgentsController : ControllerBase
{
    private readonly ITravelAgentService _travelAgentService;

    public AgentsController(ITravelAgentService travelAgentService)
    {
        _travelAgentService = travelAgentService;
    }

    [HttpGet]
    public ActionResult<PagedResult<AgentSummaryResponse>> GetAgents(int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = _travelAgentService.GetAgents(page, pageSize);

        return Ok(new PagedResult<AgentSummaryResponse>
        {
            Items = items.Select(a => new AgentSummaryResponse
            {
                Id = a.Id,
                Name = $"{a.FirstName} {a.LastName}",
                Email = a.Contact.Email,
                Phone = a.Contact.Phone,
                Specialty = a.Specialty,
                Status = a.Status,
                OrderCount = a.Orders.Count(o => o.Status != OrderStatus.Cancelled)
            }).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }
}
