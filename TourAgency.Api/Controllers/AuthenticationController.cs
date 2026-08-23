using Microsoft.AspNetCore.Mvc;
using TourAgency.Api.Authentication;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Users;
using TourAgency.Services.Models.Responses.Users;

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
        public async Task<ActionResult<UserIdResponse>> Register(RegisterRequest request)
        {
            var userId = await _userService.RegisterAsync(request);

            return Ok(new UserIdResponse { UserId = userId });
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var user = await _userService.AuthenticateAsync(request);
            
            if (user == null)
                return Unauthorized();

            var (role, email) = await _userService.GetRoleAndEmailAsync(user.Id);
            var token = _tokenGenerator.GenerateToken(user.Id.ToString(), user.Username, role, email);

            return Ok(new LoginResponse { Id = user.Id, Token = token, Role = role.ToString() });
        }
    }
}
