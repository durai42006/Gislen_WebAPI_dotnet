using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;

namespace ToDoApp_V2.Business.Interfaces
{
    public interface IAuthServices
    {
        string GenerateAccessToken(User user, string roleName);
        string GenerateRefreshToken(User user);
        Task<User> ValidateUser(int userId);

        Task<string> GetRole(int userId);
    }
}
