using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;
using ToDoApp_V2.DataAccess.Interfaces;

namespace ToDoApp_V2.DataAccess.Repositories
{
    public class UserRepository :   GenericRepository<User>, IUserRepository
    {
        private readonly PracticeDbContext _context;

        public UserRepository(PracticeDbContext context) : base(context) 
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetMaleUsers()
        {
            return _context.Users.Where(x => x.Gender == "Male").ToList();
        }
        public async Task<IEnumerable<User>> GetFemaleUsers()
        {
            return _context.Users.Where(x => x.Gender == "Female").ToList();
        }
    }
}
