using Microsoft.Extensions.Configuration;
using ShopSphere.Business.DTO;
using ShopSphere.Business.Interfaces;
using ShopSphere.DataAccess.Interfaces;
using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Services
{
    public class LoginService : ILoginService
    {

        private readonly IAuthServices _authServices;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;


        public LoginService(IAuthServices authServices, IUserRepository userRepository, IConfiguration configuration)
        {
            _authServices = authServices;
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<TokenDTO> Login(LoginDTO loginDTO)
        {

            var user = await _userRepository.GetUser(loginDTO.Email);
            if (user == null)
                return null;

            //var userPassword = await _userRepository.GetUserPassword(loginDTO.Email);

            //var providedPassword = BCrypt.Net.BCrypt.HashPassword(loginDTO.Password);

            //bool isUser = BCrypt.Net.BCrypt.Verify(loginDTO.Password, userPassword);

            //if (!isUser)
            //    return null;

            var userRole = await _userRepository.GetUserRole(loginDTO.Email);

            Console.WriteLine(userRole.ToString());

            List<Claim> claims = new List<Claim>
            { 
                  new Claim(ClaimTypes.Email, loginDTO.Email),
                  new Claim(ClaimTypes.Role, userRole)
            };


            var accessTokenExpireTime = int.Parse(_configuration["JwtSettings:AccessTokenExpireTime"]) ;
            var refreshTokenExpireTime = int.Parse(_configuration["JwtSettings:RefreshTokenExpireTime"]);

            var accessToken = await  _authServices.GenerateAccessToken(claims, accessTokenExpireTime);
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
