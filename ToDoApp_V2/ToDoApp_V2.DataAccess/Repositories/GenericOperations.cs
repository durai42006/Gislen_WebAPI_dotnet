using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;
using ToDoApp_V2.DataAccess.Interfaces;

namespace ToDoApp_V2.DataAccess.Repositories
{
    public class GenericOperations
    {
        private readonly PracticeDbContext _dbContext;
        public IGenericRepository<User> Users { get; }
        public IGenericRepository<ToDo> ToDos { get; }

        private readonly IUserRepository _userRepository;

        public GenericOperations(IGenericRepository<User> users, IGenericRepository<ToDo> todo, IUserRepository userRepository)
        {
            //_dbContext = dbcontext;
            //Users = new GenericRepository<User>(dbcontext);
            //ToDos = new GenericRepository<ToDo>(dbcontext);
            Users = users;
            ToDos = todo;
            _userRepository = userRepository;
        }


        // Get all ToDo
        public async Task<IEnumerable<ToDo>> GetAllToDo()
        {
            return await ToDos.GetAllAsync();
        }


        // This is from Entity specific repository
        public async Task<IEnumerable<User>> GetMaleUsers()
        {
            return await _userRepository.GetAllAsync();
        }
        

        

    }
}
