using ToDoApplication.DataAccess.Models;
using ToDoApplication.DTOs;

namespace ToDoApplication.Business.Interfaces
{
    public interface IToDos
    {
        Task<IEnumerable<ToDoDTO>> GetAllToDOs();

        Task<ToDoDTO> UpdateToDo(int id, ToDoDTO todoDto);

        Task<ToDoDTO> CreateToDo(ToDoDTO todoDto);

        Task<ToDoDTO> DeleteToDo(int id);
    }
}
