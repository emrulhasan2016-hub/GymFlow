using GymFlow.BLL.DTOs.Auth;
using GymFlow.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto) =>
            StatusCode(201, await _auth.RegisterAsync(dto));

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto) =>
            Ok(new { token = await _auth.LoginAsync(dto) });

        [Authorize(Policy = "AdminOnly")]
        [HttpPost("register-trainer")]
        public async Task<IActionResult> RegisterTrainer(RegisterTrainerDto dto) =>
            StatusCode(201, await _auth.RegisterTrainerAsync(dto));
    }
}
