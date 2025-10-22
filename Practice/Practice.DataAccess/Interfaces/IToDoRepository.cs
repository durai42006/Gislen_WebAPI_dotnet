using Practice.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice.DataAccess.Interfaces
{
    public interface IToDoRepository
    {
        Task<IEnumerable<ToDoSet>> GetAllToDo();

        Task<ToDoSet> GetToDo(int id);

        Task<ToDoSet> CreateToDo(ToDoSet todo);

        Task<ToDoSet> UpdateToDo(int id, ToDoSet todo);

        Task<ToDoSet> DeleteToDo(int id);

        Task<int> SaveModifications();

        //Task<IEnumerable<ToDoSet>> GetToDoByTitle(string title);

        //Task<IEnumerable<ToDoSet>> GetToDoByStatus(string title);


    }
}
