using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Employees;
using TourAgency.Services.Models.Responses.Users;

namespace TourAgency.Api.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [Authorize(Roles = "Administrator")]
    public class EmployeesControler(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;

        [HttpPost("travel-agents")]
        public async Task<ActionResult<UserIdResponse>> CreateTravelAgent(CreateEmployeeRequest request)
        {
            var userId = await _userService.RegisterEmployeeAsync(request, "TravelAgent");

            return Ok(new UserIdResponse { UserId = userId });
        }

        [HttpPost("administrators")]
        public async Task<ActionResult<UserIdResponse>> CreateAdministrator(CreateEmployeeRequest request)
        {
            var userId = await _userService.RegisterEmployeeAsync(request, "Admin");

            return Ok(new UserIdResponse { UserId = userId });
        }
    }
}
