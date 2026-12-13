using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Users;
using TourAgency.Contracts.Responses.Users;

namespace TourAgency.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthenticationController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserIdResponse>> Register(RegisterRequest request)
        {
            try
            {
                var userId = await _userService.RegisterAsync(request);
                return Ok(new UserIdResponse { UserId = userId });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var user = await _userService.AuthenticateAsync(request);
            if (user == null)
            {
                return Unauthorized();
            }

            var (role, email, firstName) = await _userService.GetRoleAndEmailAsync(user.Id);

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, role.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.GivenName, firstName),
            }, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true });

            return Ok(new LoginResponse { Id = user.Id, Username = user.Username, Role = role.ToString(), FirstName = firstName });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok();
        }

        [HttpGet("me")]
        [Authorize]
        public ActionResult<LoginResponse> Me()
        {
            return Ok(new LoginResponse
            {
                Id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                Username = User.FindFirstValue(ClaimTypes.Name)!,
                Role = User.FindFirstValue(ClaimTypes.Role)!,
                FirstName = User.FindFirstValue(ClaimTypes.GivenName)!
            });
        }
    }
}
