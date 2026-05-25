using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using SchoolApp.API.Models;
using SchoolApp.API.Services;

namespace SchoolApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto user)
        {
            var result = await _authService.Register(user);
              return Ok(new { message = "User Registered" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.Login(dto.Email, dto.Password);

            if (token == null)
                return Unauthorized("Invalid credentials");

            return Ok(new { token = token });
        }
    }
}