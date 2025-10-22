using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;

namespace ToDoApp_V2.DataAccess.Interfaces
{
    public interface IToDoRepository
    {
        Task<IEnumerable<ToDo>> GetAllToDo();

        Task<ToDo> GetToDo(int id);

        Task<List<ToDo>> GetToDoByUserID(int userId);

        Task<ToDo> CreateToDo(ToDo todo);

        Task<ToDo> UpdateToDo(int id, ToDo todo);

        Task<ToDo> DeleteToDo(int id);

        Task<int> SaveModifications();

        Task<User> GetUser(int userId);

        Task<string?> GetRole(int userId);

        //Task<IEnumerable<ToDoSet>> GetToDoByTitle(string title);

        //Task<IEnumerable<ToDoSet>> GetToDoByStatus(string title);
    }
}
