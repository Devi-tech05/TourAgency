using Microsoft.AspNetCore.Mvc;
using TourAgency.Api.Authentication;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Users;

namespace TourAgency.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtTokenGenerator _tokenGenerator;

        public AuthenticationController(IUserService userService, JwtTokenGenerator tokenGenerator)
        {
            _userService = userService;
            _tokenGenerator = tokenGenerator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequest request)
        {
            var userId = await _userService.RegisterAsync(request);

            return Ok(new { userId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequest request)
        {
            var user = await _userService.AuthenticateAsync(request);
            if (user == null)
                return Unauthorized();

            var role = await _userService.GetRoleAsync(user.Id);
            var token = _tokenGenerator.GenerateToken(user.Id.ToString(), user.Username, role);

            return Ok(new { token });
        }
    }
}
