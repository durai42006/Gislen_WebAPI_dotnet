using CheckProject1.Business.DTO;
using CheckProject1.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CheckProject1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppController : ControllerBase
    {
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        public AppController(IAuthServices authServices,IConfiguration configuration)
        {
            _authServices = authServices;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [Route("login")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Login(LoginDTO loginDto)
        {
            
            var user = await _authServices.VerifyUser(loginDto.UserId);

            if (user == null)
            {
                return Unauthorized("User not found");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, "User"),
            };

            var accessToken = await _authServices.GenerateAccessToken(user, claims, int.Parse(_configuration["JwtSettings:AccessTokenTiming"] ?? "3"));
            var refreshToken = await  _authServices.GenerateRefreshToken(user, claims, int.Parse(_configuration["JwtSettings:RefreshTokenTiming"] ?? "3"));

            var token = new { AccessToken = accessToken, RefreshToken = refreshToken };

            return Ok(token);
        }




        [Authorize(Roles = "User,Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public string Sensitive()
        {
            return "This is sensitive information : ********";
        }
    }
}
