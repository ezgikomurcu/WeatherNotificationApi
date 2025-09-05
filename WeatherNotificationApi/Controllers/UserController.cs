using Microsoft.AspNetCore.Mvc;
using WeatherNotificationApi.DTOs;
using WeatherNotificationApi.Services;

namespace WeatherNotificationApi.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequest request)
        {
            var result = await _userService.RegisterAsync(request);
            return result.Success ? Ok(result.Message) : BadRequest(result.Message);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequest request)
        {
            var result = await _userService.LoginAsync(request);
            return result.Success ? Ok(result.Message) : Unauthorized(result.Message);
        }
    }
}