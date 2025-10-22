using Microsoft.IdentityModel.Tokens;
using Practice.DataAccess.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Practice.API.HelperClass
{
    public interface IAuthService
    {
        string GenerateJwtToken(string userName);
    }
}
