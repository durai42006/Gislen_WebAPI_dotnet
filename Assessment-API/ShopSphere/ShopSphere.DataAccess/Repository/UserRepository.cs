using Microsoft.EntityFrameworkCore;
using ShopSphere.DataAccess.Context;
using ShopSphere.DataAccess.Interfaces;
using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly MainDbContext _dbContext;

        public UserRepository(MainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<string> GetUserRole(string email)
        {
            var userRole = _dbContext.Users.Where(x => x.Email == email).Select(x => x.Role.RoleName).FirstOrDefault().ToString();


            return userRole;
        }

        public async Task<User> GetUser(string email)
        {
            var user = _dbContext.Users.Where(x => x.Email == email).FirstOrDefault();

            return user;
        }

        public async Task<string> GetUserPassword(string email)
        {
            var userPassword =  _dbContext.Users.Where(x=>x.Email == email).Select(x=>x.Password).ToString();

            return userPassword;
        }

       
    }
}
