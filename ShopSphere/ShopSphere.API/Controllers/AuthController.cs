using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ShopSphere.Business.DTO;
using ShopSphere.Business.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ShopSphere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly  ILoginService _loginService;
        private readonly IRegisterService _registerService;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;

        public AuthController(ILoginService loginService, IRegisterService registerService, IAuthServices authServices, IConfiguration configuration)
        {
            _loginService = loginService;
            _registerService = registerService;
            _authServices = authServices;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("/register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<string> Register([FromBody] RegisterDTO registerDTO)
        {
            await _registerService.Register(registerDTO);
            return "Successfully created";
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("/login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TokenDTO>> GetToken(LoginDTO loginDTO)
        {
            var token = await _loginService.Login(loginDTO);
            if(token ==null)
            {
                return Unauthorized("User email or password is incorrect");
            }
            return token;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("/refresh-token")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TokenDTO>> RefreshToken(TokenDTO token)
        {
            var userMail = User.FindFirst(ClaimTypes.Email)?.Value;

            var user = _authServices.GetUser(userMail);

            if (user == null)
                return NotFound("Invalid Token");

            var tokenHandler = new JwtSecurityTokenHandler();

            var issuer = _configuration["JwtSettings:Issuer"];
            var audience = _configuration["JwtSettings:Audience"];
            var secretKey = _configuration["JwtSettings:SecretKey"];
            var accessTokenExpireTime = int.Parse(_configuration["JwtSettings:AccessTokenExpireTime"]);
            var refreshTokenExpireTime = int.Parse(_configuration["JwtSettings:RefreshTokenExpireTime"]);

            var principle = tokenHandler.ValidateToken(token.RefreshToken, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero

            }, out SecurityToken validatedToken);

            var claims = User.Claims.ToList();

            var accessToken = await _authServices.GenerateAccessToken(claims, accessTokenExpireTime);
            var refreshToken = await _authServices.GenerateRefreshToken(claims, refreshTokenExpireTime);

            var tokens = new TokenDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            return tokens;
        }

    }
}
