using Microsoft.AspNetCore.Mvc;
using StarWarsMovieManager.Application.DTOs;
using StarWarsMovieManager.Application.Services;

namespace StarWarsMovieManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Ruta: /api/auth
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService) => _userService = userService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _userService.RegisterAsync(dto);
            if (!result.Success) return BadRequest(new { error = result.ErrorMessage });
            return Ok(new { message = "✅ Usuario registrado", token = result.Token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _userService.LoginAsync(dto);
            if (!result.Success) return Unauthorized(new { error = "Credenciales inválidas" });
            return Ok(new { token = result.Token });
        }
    }
}