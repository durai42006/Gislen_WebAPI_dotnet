using Microsoft.IdentityModel.Tokens;
using Practice.DataAccess.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Practice.API.HelperClass
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        private readonly IToDoRepository _userRepo;

        public AuthService(IConfiguration config, IToDoRepository userRepo)
        {
            _config = config;
            _userRepo = userRepo;
        }

        public string GenerateJwtToken(string username)
        {
            var secretKey = _config["JwtSettings:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Add claims (info stored in token)
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Admin") 
            };

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public bool ValidateUser(string username, string password)
        {
            //return _userRepo.CheckUser(username, password);
            return true;
        }
    }
}
