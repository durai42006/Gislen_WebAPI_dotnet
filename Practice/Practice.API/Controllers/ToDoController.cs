using DTO;
using Microsoft.AspNetCore.Mvc;
using Practice.Business.Interfaces;
using Practice.DataAccess.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Practice.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoServices _services;
        public ToDoController(IToDoServices services)
        {
            _services = services;
        }

        // GET - All todos
        // CACHE - In-Memory Cache used
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ToDoDTO>>> Get()
        {
            try
            {
                var allToDo = await _services.GetAllToDo();
                return Ok(allToDo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // GET - todo by Id
        [HttpGet]
        [Route("getid/{id}")]
        [ResponseCache(CacheProfileName = "10SecDuration")]
        public async Task<ActionResult<ToDoDTO>> Get(int id)
        {
            try
            {
                var toDo = await _services.GetToDo(id);
                return Ok(toDo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST - create new todo record
        [HttpPost("newRecord")]
        public async Task<ActionResult<ToDoDTO>> Create(ToDoDTO todoDTO)
        {
            try
            {
                return await _services.CreateToDo(todoDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // PATCH - Update existing record
        [HttpPatch]
        public async Task<ActionResult<ToDoDTO>> Update(int id, UpdateDTO toDoDTO)
        {
            try
            {
                var updatedToDoDTO =await _services.UpdateToDo(id, toDoDTO);
                
                return Ok(updatedToDoDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // DELETE - Remove one record by id
        [HttpDelete]
        public async Task<ActionResult<ToDoDTO>> Delete(int id)
        {
            try
            {
                var deletedDTO = await _services.DeleteToDo(id);

                return Ok(deletedDTO);
            }
            catch (Exception ex)
            {
                return NotFound($"{ex.Message}");
            }
        }
        
        
    }
}
