using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Interfaces
{
    public interface IUserRepository
    {
        Task<string> GetUserRole(string email);

        Task<User> GetUser(string email);

        Task<string> GetUserPassword(string email);
    }
}
