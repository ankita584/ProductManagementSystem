using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Interfaces;

namespace ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(
            LoginRequestDto request)
        {
            if (request.UserName != "admin"
                || request.Password != "admin123")
            {
                return Unauthorized();
            }

            var accessToken =
                _jwtService.GenerateToken(
                    request.UserName,
                    "Admin");

            var refreshToken =
                Guid.NewGuid().ToString();

            return Ok(new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }
    }
}
