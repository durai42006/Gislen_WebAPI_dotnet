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
    public class ToDoRepository : IToDoRepository
    {

        private readonly PracticeDbContext _context;

        public ToDoRepository(PracticeDbContext context)
        {
            _context = context;
        }

        // Get all records from DB
        public async Task<IEnumerable<ToDo>> GetAllToDo()
        {
            return _context.ToDos.ToList();
        }

        // Get one record from DB
        public async Task<ToDo> GetToDo(int id)
        {
            return await _context.ToDos.FindAsync(id);
        }


        // Get todo by userid
        public async Task<List<ToDo>> GetToDoByUserID(int userId)
        {
            return await _context.ToDos.Where(todo=> todo.UserId == userId).ToListAsync();
        }

        // Create new todo record in DB
        public async Task<ToDo> CreateToDo(ToDo todo)
        {
            await _context.ToDos.AddAsync(todo);

            return todo;
        }

        // Update one todo
        public async Task<ToDo> UpdateToDo(int id, ToDo todo)
        {
            
            //_context.Entry(findedToDo).CurrentValues.SetValues(todo);  //This is alter way

            _context.Update(todo);

            return todo;

        }

        // Delete one todo from DB
        public async Task<ToDo> DeleteToDo(int id)
        {
            var todo = await _context.ToDos.FindAsync(id);
            _context.ToDos.Remove(todo);

            return todo;
        }

        // Save changes
        public async Task<int> SaveModifications()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<User> GetUser(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<string?> GetRole(int userId)
        {
           return  await _context.Users
                 .Where(x => x.UserId == userId)
                .Select(x => x.Role.RoleName)
                .FirstOrDefaultAsync();

        }
    }
}
