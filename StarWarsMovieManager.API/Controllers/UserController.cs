using Microsoft.AspNetCore.Mvc;
using StarWarsMovieManager.Application.DTOs;
using StarWarsMovieManager.Application.Services;
using StarWarsMovies.Application.DTOs;
using StarWarsMovies.Application.Services;

namespace StarWarsMovies.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _userService.RegisterAsync(dto);
            if (result.Success)
                return Ok(new { message = "✅ Usuario registrado correctamente" });

            return BadRequest(new { error = result.ErrorMessage });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _userService.LoginAsync(dto);
            if (token != null)
                return Ok(new { token });

            return Unauthorized(new { error = "❌ Credenciales inválidas" });
        }
    }
}