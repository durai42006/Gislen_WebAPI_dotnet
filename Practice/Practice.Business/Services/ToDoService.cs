using AutoMapper;
using DTO;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Practice.API;
using Practice.Business.Interfaces;
using Practice.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice.Business.Services
{
    public class ToDoService : IToDoServices
    {

        private readonly IMapper _mapper;
        private readonly IToDoRepository _repository;
        private readonly IMemoryCache _memoryCache;

        public ToDoService(IMapper mapper, IToDoRepository repository, IMemoryCache memoryCache)
        {
            _mapper = mapper;
            _repository = repository;
            _memoryCache = memoryCache;
        }

        // Get all todo records
        public async Task<IEnumerable<ToDoDTO>> GetAllToDo()
        {
            try
            {
                const string cacheKey = "AllProducts";

                bool isCache = true;

                if(! _memoryCache.TryGetValue(cacheKey, out IEnumerable<ToDoSet> allToDos))
                {
                    isCache = false;

                    allToDos = await _repository.GetAllToDo();

                    if (allToDos.IsNullOrEmpty())
                    {
                        throw new Exception("No Data found");
                    }

                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromSeconds(2))
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(5)); // set cache expiration

                    _memoryCache.Set(cacheKey, allToDos,cacheEntryOptions); // set cache

                }

                /************/
                // This block is to check result from cache or not
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("From Cache :{0}",isCache);
                Console.ResetColor();
                /************/

                return _mapper.Map<IEnumerable<ToDoDTO>>(allToDos); 
            }
            catch (Exception ex)
            {
                throw new Exception($"Data retrieval failed : {ex.Message}");
            }
        }

        // Get single record by todo id
        public async Task<ToDoDTO> GetToDo(int id)
        {
            try
            {
                var todo = await _repository.GetToDo(id);

                return _mapper.Map<ToDoDTO>(todo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        // Create new todo record
        public async Task<ToDoDTO> CreateToDo(ToDoDTO todoDTO)
        {
            try
            {

                var todo = _mapper.Map<ToDoSet>(todoDTO);

                var createdToDo = await _repository.CreateToDo(todo);

                await _repository.SaveModifications();

                if(createdToDo == null)
                {
                    throw new Exception("Creation failed");
                }

                return _mapper.Map<ToDoDTO>(createdToDo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<ToDoDTO> UpdateToDo(int id,UpdateDTO todoDTO)
        {
            try
            {
                var findedToDO = await _repository.GetToDo(id);

                _mapper.Map(todoDTO,findedToDO);

                var updatedToDo = await _repository.UpdateToDo(id,findedToDO);

                await _repository.SaveModifications();

                return _mapper.Map<ToDoDTO>(updatedToDo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<ToDoDTO> DeleteToDo(int id)
        {
            try
            {
                var deletedToDo = await _repository.DeleteToDo(id);

                await _repository.SaveModifications();

                return _mapper.Map<ToDoDTO>(deletedToDo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //Task<IEnumerable<ToDoDTO>> GetToDoByTitle(string title);

        //Task<IEnumerable<ToDoDTO>> GetToDoByStatus(string title);
    }
}
