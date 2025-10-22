using Microsoft.AspNetCore.Http.HttpResults;
using ToDoApplication.Business.Interfaces;
using ToDoApplication.DataAccess.Models;
using ToDoApplication.DataAccess.Repositories.Interfaces;
using ToDoApplication.DTOs;

namespace ToDoApplication.Business.Services
{
    public class ToDos : IToDos
    {
        private readonly IToDoRepository _repository;

        public ToDos(IToDoRepository repository)
        {
            _repository = repository;
        }


        // Get - all todos
        public async Task<IEnumerable<ToDoDTO>> GetAllToDOs()
        {

            try
            {
                var todos = await _repository.GetAllToDo();


                var allToDo = todos.Select(todos => new ToDoDTO
                {
                    Title = todos.Title,
                    Description = todos.Description,
                    CreatedAt = DateOnly.FromDateTime(todos.CreatedAt),
                    Status = todos.IsCompleted ? "Completed" : "Pending"
                });

                return allToDo;
            }
            catch (Exception ex)
            {
                return new List<ToDoDTO>();
            }
        }

        // Post - todo
        public async Task<ToDoDTO> CreateToDo(ToDoDTO todoDto)
        {
            try
            {

                var todo =  new ToDo()
                {
                    Title = todoDto.Title,
                    Description = todoDto.Description,
                    IsCompleted = todoDto.Status == "Completed" ? true : false,
                    CreatedAt = todoDto.CreatedAt.ToDateTime(TimeOnly.MinValue)
                };

                Boolean output = await _repository.PostToDo(todo);

                if(!output)
                {
                    return new ToDoDTO();
                }
                

                return todoDto;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Some error occured while passing data to create");
                return new ToDoDTO();
            }

        }


        // Update - todo
        public async Task<ToDoDTO> UpdateToDo(int id, ToDoDTO todoDto)
        {
            try
            {
                var todo = new ToDo()
                {
                    Title = todoDto.Title,
                    Description = todoDto.Description,
                    IsCompleted = todoDto.Status == "Completed" ? true : false,
                    CreatedAt = todoDto.CreatedAt.ToDateTime(TimeOnly.MinValue)
                };

                Boolean output = await _repository.UpdateToDo(id, todo);

                if(!output)
                {
                    return new ToDoDTO();
                }
                return todoDto;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new ToDoDTO();
            }
        }

        // Delete - todo
        public async Task<ToDoDTO> DeleteToDo(int id)
        {
            try
            {
                ToDo  output = await _repository.DeleteToDo(id);

                if(output == null)
                {
                    throw new Exception("No such data to delete");
                }


                ToDoDTO todoDto = new ToDoDTO()
                {
                    Title=output.Title,
                    Description = output.Description,
                    CreatedAt = DateOnly.FromDateTime(output.CreatedAt),
                    Status = output.IsCompleted ? "Completed" : "Pending"
                };

                return  todoDto;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new ToDoDTO();
            }
        }
    }
}
