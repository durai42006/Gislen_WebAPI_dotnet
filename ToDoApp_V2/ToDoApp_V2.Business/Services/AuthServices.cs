using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;
using ToDoApp_V2.Business.Interfaces;
using ToDoApp_V2.DataAccess.Interfaces;

namespace ToDoApp_V2.Business.Services
{
    public class AuthServices : IAuthServices
    {

        private readonly IConfiguration _config;

        private readonly IToDoRepository _userRepo;

        public AuthServices(IConfiguration config, IToDoRepository userRepo)
        {
            _config = config;
            _userRepo = userRepo;
        }

        public string GenerateAccessToken(User user, string roleName)
        {
            var secretKey = _config["JwtSettings:SecretKey"]; // secret key from appsettings.json

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)); // Symmetric key

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Signing Credential

            // Add claims (info stored in token)
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Role, roleName)
            };

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddSeconds(int.Parse(_config["JwtSettings:AccessTokenExpiringTime"]?? "3")),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
           
        }

        public string GenerateRefreshToken(User user)
        {
            var secretKey = _config["JwtSettings:SecretKey"]; // secret key from appsettings.json

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)); // Symmetric key

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Signing Credential

            // Add claims (info stored in token)
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            //new Claim(ClaimTypes)
            };

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["JwtSettings:RefreshTokenExpiringTime"] ?? "30")),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<User> ValidateUser(int userId)
        {
            return await _userRepo.GetUser(userId);
        }

        public async Task<string> GetRole(int userId)
        {
            return await _userRepo.GetRole(userId);
        }
    }
}
