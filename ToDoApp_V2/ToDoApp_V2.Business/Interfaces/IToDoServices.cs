using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;
using ToDoApp_V2.Business.DTO;

namespace ToDoApp_V2.Business.Interfaces
{
    public interface IToDoServices
    {
        Task<IReadOnlyList<ToDoDTO>> GetAllToDo();

        Task<ToDoDTO> GetToDo(int id);

        Task<ToDoDTO> CreateToDo(ToDoDTO todoDTO);

        Task<ToDoDTO> UpdateToDo(int id, UpdateDTO todoDTO);

        Task<ToDoDTO> DeleteToDo(int id, int userId);

        Task<IReadOnlyList<ToDoDTO>> GetToDoByUserId(int userId);

        //Task<IEnumerable<ToDoDTO>> GetToDoByTitle(string title);

        //Task<IEnumerable<ToDoDTO>> GetToDoByStatus(string title);
    }
}
