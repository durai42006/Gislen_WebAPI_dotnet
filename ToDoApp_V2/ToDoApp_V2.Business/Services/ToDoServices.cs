using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

using Microsoft.Extensions.Logging;
using ToDoApp_V2.API;
using ToDoApp_V2.Business.CustomExceptions;
using ToDoApp_V2.Business.DTO;
using ToDoApp_V2.Business.Interfaces;
using ToDoApp_V2.DataAccess.Interfaces;

namespace ToDoApp_V2.Business.Services
{
    public class ToDoService : IToDoServices
    {

        private readonly IMapper _mapper;
        private readonly IToDoRepository _repository;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<ToDoService> _logger;
        private readonly IConfiguration _configuration;

        public ToDoService(IMapper mapper, IToDoRepository repository, IMemoryCache memoryCache, ILogger<ToDoService> logger,IConfiguration configuration)
        {
            _mapper = mapper;
            _repository = repository;
            _memoryCache = memoryCache;
            _logger = logger;
            _configuration = configuration;
        }

        // Get all todo records
        public async Task<IReadOnlyList<ToDoDTO>> GetAllToDo()
        {
            const string cacheKey = "AllProducts";
            bool isCache = true;

            if (!_memoryCache.TryGetValue(cacheKey, out IEnumerable<ToDo> allToDos))
            {
                isCache = false;

                allToDos = await _repository.GetAllToDo();

                if (!allToDos.Any())
                {
                    throw new NotFoundException("No data found");
                }

                int slidingSeconds = int.Parse(_configuration["CacheSettings:SlidingExpirationSeconds"]);
                int absoluteSeconds = int.Parse(_configuration["CacheSettings:AbsoluteExpirationSeconds"]);


                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromSeconds(slidingSeconds))
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(absoluteSeconds));

                _memoryCache.Set(cacheKey, allToDos, cacheEntryOptions);
            }

            _logger.LogInformation("GetAllToDo called. From Cache: {0}", isCache);


            return _mapper.Map<IReadOnlyList<ToDoDTO>>(allToDos);
        }


        // Get single record by todo id
        public async Task<ToDoDTO> GetToDo(int id)
        {
            var todo = await _repository.GetToDo(id);
            if (todo == null)
            {
                throw new NotFoundException($"Todo with ID {id} not found");
            }

            return _mapper.Map<ToDoDTO>(todo);
        }


        // Create new todo record
        public async Task<ToDoDTO> CreateToDo(ToDoDTO todoDTO)
        {
            var todo = _mapper.Map<ToDo>(todoDTO);

            var createdToDo = await _repository.CreateToDo(todo);
            if (createdToDo == null)
            {
                throw new ValidationException("Creation failed");
            }

            await _repository.SaveModifications();

            return _mapper.Map<ToDoDTO>(createdToDo);
        }


        public async Task<ToDoDTO> UpdateToDo(int id, UpdateDTO todoDTO)
        {
            var existingToDo = await _repository.GetToDo(id);
            if (existingToDo == null)
            {
                throw new NotFoundException($"Todo with ID {id} not found");
            }

            _mapper.Map(todoDTO, existingToDo);

            var updatedToDo = await _repository.UpdateToDo(id, existingToDo);
            await _repository.SaveModifications();

            return _mapper.Map<ToDoDTO>(updatedToDo);
        }


        public async Task<ToDoDTO> DeleteToDo(int todoid, int userId )
        {
            
            var todo = await _repository.GetToDo(todoid);


            if (todo == null)
            {
                throw new NotFoundException($"Todo with ID {todoid} not found");
            }

            if(todo.UserId != userId)
            {
                throw new UnauthorizedException("You can delete your todo only");
            }

            var deletedToDo = await _repository.DeleteToDo(todoid);

            await _repository.SaveModifications();

            return _mapper.Map<ToDoDTO>(deletedToDo);
        }

        public async Task<IReadOnlyList<ToDoDTO>> GetToDoByUserId(int userId)
        {
            var todoList = await _repository.GetToDoByUserID(userId);

            if (todoList == null || !todoList.Any())
            {
                throw new NotFoundException($"No todos found for user ID {userId}");
            }

            return _mapper.Map<IReadOnlyList<ToDoDTO>>(todoList);
        }



        //Task<IEnumerable<ToDoDTO>> GetToDoByTitle(string title);

        //Task<IEnumerable<ToDoDTO>> GetToDoByStatus(string title);
    }
}
