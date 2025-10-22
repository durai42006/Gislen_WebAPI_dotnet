using DTO;
using Practice.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice.Business.Interfaces
{
    public interface IToDoServices
    {
        Task<IEnumerable<ToDoDTO>> GetAllToDo();

        Task<ToDoDTO> GetToDo(int id);

        Task<ToDoDTO> CreateToDo(ToDoDTO todoDTO);

        Task<ToDoDTO> UpdateToDo(int id,UpdateDTO todoDTO);

        Task<ToDoDTO> DeleteToDo(int id);

        //Task<IEnumerable<ToDoDTO>> GetToDoByTitle(string title);

        //Task<IEnumerable<ToDoDTO>> GetToDoByStatus(string title);
    }
}
