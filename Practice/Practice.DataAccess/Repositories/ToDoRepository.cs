using Practice.API;
using Practice.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice.DataAccess.Repositories
{
    public class ToDoRepository : IToDoRepository
    {

        private readonly PracticeDbContext _context;

        public ToDoRepository(PracticeDbContext context)
        {
            _context = context;
        }

        // Get all records from DB
        public async Task<IEnumerable<ToDoSet>> GetAllToDo()
        {
                return _context.ToDoSets.ToList();
        }

        // Get one record from DB
        public async Task<ToDoSet> GetToDo(int id)
        {
                return await _context.ToDoSets.FindAsync(id);
        }

        // Create new todo record in DB
        public async Task<ToDoSet> CreateToDo(ToDoSet todo)
        {
                await _context.ToDoSets.AddAsync(todo);

                return todo;
        }

        // Update one todo
        public async Task<ToDoSet> UpdateToDo(int id,ToDoSet todo)
        {
                //var findedToDo = await _context.ToDoSets.FindAsync(id);

                //if (findedToDo == null )
                //{
                //    throw new Exception("ID or Value is invalid to update");
                //}

                //_context.Entry(findedToDo).CurrentValues.SetValues(todo);  //This is alter way

                _context.Update(todo);

                return todo;
            
        }

        // Delete one todo from DB
        public async Task<ToDoSet> DeleteToDo(int id)
        {
              var todo = await _context.ToDoSets.FindAsync(id);
                _context.ToDoSets.Remove(todo);

                return todo;
        }

        public async Task<int> SaveModifications()
        {
           return await _context.SaveChangesAsync();
        }


    }
}
