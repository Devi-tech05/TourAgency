using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TourAgency.Contracts.Responses.Users;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;

        [HttpGet("me")]
        public async Task<ActionResult<UserProfileResponse>> GetMe()
        {
            var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var (firstName, lastName, email, phone, address, personalId, dob) = await _userService.GetProfileAsync(id);

            return Ok(new UserProfileResponse
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                Address = address,
                PersonalId = personalId,
                DoB = dob
            });
        }
    }
}
