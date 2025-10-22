using CheckProject1.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace CheckProject1.Business.Interfaces
{
    public interface IAuthServices
    {
        Task<User> VerifyUser(int userId);
        Task<string> GenerateToken(User user, List<Claim> claims, int time);
        Task<string> GenerateAccessToken(User user, List<Claim> claims, int time);
        Task<string> GenerateRefreshToken(User user, List<Claim> claims, int time);
    }
}
