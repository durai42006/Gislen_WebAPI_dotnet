using ToDoApplication.DataAccess.Models;

namespace ToDoApplication.DataAccess.Repositories.Interfaces
{
    public interface IToDoRepository
    {
    
        Task<IEnumerable<ToDo>> GetAllToDo();

        Task<Boolean> PostToDo(ToDo todo);

        Task<Boolean> UpdateToDo(int id, ToDo todo);

        Task<ToDo> DeleteToDo(int id);

    }
}
