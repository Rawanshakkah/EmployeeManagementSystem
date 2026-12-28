using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.DTOs;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            return await _service.RegisterAsync(dto)
                ? Ok("User registered")
                : Conflict("Username already exists");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _service.LoginAsync(dto);
            return token == null
                ? Unauthorized("Wrong username or password")
                : Ok(new { token });
        }
    }
}