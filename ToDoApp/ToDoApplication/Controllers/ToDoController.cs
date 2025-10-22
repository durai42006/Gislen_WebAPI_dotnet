using Microsoft.AspNetCore.Mvc;
using ToDoApplication.Business.Interfaces;
using ToDoApplication.Business.Services;
using ToDoApplication.DataAccess.Models;
using ToDoApplication.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ToDoApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IToDos _service;

        public ToDoController(IToDos service)
        {
            _service = service;
        }
         

        // GET: api/<ToDoController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ToDo>>> GetAllTodos()
        {

            try
            {
                var allToDos = await _service.GetAllToDOs();
               
                if(allToDos.Any())
                {
                    return Ok(allToDos);
                }
                else
                {
                    return NotFound();
                }
            }
            catch(Exception ex)
            {
                return StatusCode(500, "Error occured while getting data");
            }
        }

        // POST api/<ToDoController>
        [HttpPost]
        public async Task<ActionResult<ToDoDTO>> Post( ToDoDTO toDoDTO)
        {
            try
            {
                var output =await _service.CreateToDo(toDoDTO);

                if (output == null)
                {
                    return BadRequest("Invalid input format or some error");
                }

                return Ok(output);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // PUT api/<ToDoController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ToDoDTO>> Put(int id, ToDoDTO todoDto)
        {
            try
            {
                var output = await _service.UpdateToDo(id, todoDto);

                if (output == null)
                {
                    return BadRequest("No such data to update or some error");
                }

                return Ok(output);

            }
            catch (Exception ex) 
            {
                return BadRequest("Exception occured");
            }

        }

        // DELETE api/<ToDoController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ToDoDTO>> Delete(int id)
        {
            try
            {
                var output = await _service.DeleteToDo(id);

                if(output == null)
                {
                    return BadRequest("No such data to delete or some error");
                }
                return Ok(output);
            }
            catch(Exception ex)
            {
                return BadRequest("Exception occured");
            }
        }
    }
}
