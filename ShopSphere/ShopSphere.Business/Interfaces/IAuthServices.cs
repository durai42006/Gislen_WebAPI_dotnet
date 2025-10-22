using ShopSphere.Business.DTO;
using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Interfaces
{
    public interface IAuthServices
    {
        Task<string> GenerateToken(List<Claim> _claims, int _time);
        Task<string> GenerateAccessToken(List<Claim> _claims, int _time);
        Task<string> GenerateRefreshToken(List<Claim> _claims, int _time);

        Task<User> GetUser(string email);
    }
}
