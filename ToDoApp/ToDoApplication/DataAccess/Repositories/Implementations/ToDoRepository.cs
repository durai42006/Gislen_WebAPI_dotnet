using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Transactions;
using ToDoApplication.Business.Services;
using ToDoApplication.DataAccess.Models;
using ToDoApplication.DataAccess.Repositories.Interfaces;

namespace ToDoApplication.DataAccess.Repositories.Implementations
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly AppDbContext _context;

        public ToDoRepository(AppDbContext context)
        {
            _context = context;
        }


        // Get all ToDos
        public async Task<IEnumerable<ToDo>> GetAllToDo()
        {
            
            try
            {
                var allToDos = await _context.ToDoSet.ToListAsync();
                return allToDos;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured while getting data");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
                return new List<ToDo>();
            }
        }

        // Post todo
        public async Task<Boolean> PostToDo(ToDo todo)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync() ;
            
                try
                {
                    await _context.ToDoSet.AddAsync(todo);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return true;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("Error Occured while inserting data");
                    Console.ResetColor();
                    Console.WriteLine(ex.Message);

                    await transaction.RollbackAsync();    

                    return false;

                }
        }

        // Put todo
        public async Task<Boolean> UpdateToDo(int id, ToDo todo)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync() ;

            try
            {
                var todoData = _context.ToDoSet.FirstOrDefault(x => x.Id == id);

                if (todoData == null)
                    return false;

                todoData.Title = todo.Title;
                todoData.Description = todo.Description;
                todoData.CreatedAt = todo.CreatedAt;
                todoData.IsCompleted = todo.IsCompleted;

                _context.ToDoSet.Update(todoData);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured while updating");
                Console.ResetColor();

                Console.WriteLine(ex.Message);

                return false;
            }
        }

        // Delete todo
        public async Task<ToDo> DeleteToDo(int id)
        {
            try
            {
                var todo = await _context.ToDoSet.FindAsync(id);

                if (todo == null)
                {
                    throw new Exception("No such data to delete");
                }

                _context.ToDoSet.Remove(todo);

                await _context.SaveChangesAsync();

                return todo;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured while deleting");
                Console.ResetColor();

                Console.WriteLine(ex.Message);

                return new ToDo();
            }

        }
    }
}
