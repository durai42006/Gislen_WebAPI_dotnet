using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopSphere.Business.DTO;
using ShopSphere.Business.Interfaces;
using ShopSphere.DataAccess.Interfaces;
using ShopSphere.DataAccess.Models;
using ShopSphere.DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Services
{
    public class AuthServices : IAuthServices
    {

        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public AuthServices(IConfiguration configuration, IUserRepository userRepository)
        {
            _configuration = configuration;
            _userRepository = userRepository;
        }

        public async Task<string> GenerateToken(List<Claim> _claims, int _time)
        {
            var _issuer = _configuration["JwtSettings:Issuer"];
            var _audience = _configuration["JwtSettings:Audience"];


            var secretKey = _configuration["JwtSettings:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var signingKey = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);



            var token = new JwtSecurityToken
            (
                issuer: _issuer,
                audience: _audience,
                claims: _claims,
                expires: DateTime.UtcNow.AddMinutes(_time),
                signingCredentials : signingKey
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public async Task<string> GenerateAccessToken(List<Claim> claims, int _time)
        {
            return await GenerateToken(claims, _time);
        }
        public async Task<string> GenerateRefreshToken(List<Claim> claims, int _time)
        {
            return await GenerateToken(claims, _time);
        }

        public async Task<User> GetUser(string email)
        {
            return await _userRepository.GetUser(email);
        }
    }
}
