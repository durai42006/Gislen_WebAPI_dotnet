using CheckProject1.API;
using CheckProject1.Business.Interfaces;
using CheckProject1.DataAccess.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CheckProject1.Business.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IConfiguration _configuration;
        private readonly IGenericRepository<User> _userRepository;  

        public AuthServices(IConfiguration configuration, IGenericRepository<User> userRepository)
        {
            _configuration = configuration;
            _userRepository = userRepository;
        }


        public async Task<string> GenerateToken(User user, List<Claim> claims, int time)
        {
            var secretKey = _configuration["JwtSettings:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));  
            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
            (
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims : claims,
                expires: DateTime.UtcNow.AddMinutes(time),
                signingCredentials: credential
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<string> GenerateAccessToken(User user, List<Claim> claims, int time)
        {
            return await GenerateToken(user, claims, time);
        }
        public async Task<string> GenerateRefreshToken(User user, List<Claim> claims, int time)
        {
            return await GenerateToken(user,claims, time);
        }

        public async Task<User> VerifyUser(int userId)
        {
            var user = await _userRepository.GetById(userId);
            Console.WriteLine(user.UserId);
            Console.WriteLine(user.Name);
            return user;
        }
    }
}
