using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using ToDoApp_V2.Business.CustomExceptions;
using ToDoApp_V2.Business.DTO;
using ToDoApp_V2.Business.Interfaces;

namespace ToDoApp_V2.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoServices _todoServices;
        private readonly IValidator<ToDoDTO> _validator;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;

        public ToDoController(IToDoServices services, IAuthServices authServices, IValidator<ToDoDTO> validator, IConfiguration configuration)
        {
            _todoServices = services;
            _authServices = authServices;
            _validator = validator;
            _configuration = configuration;
        }

        // GET - All todos
        [HttpGet("/allTodo")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<IEnumerable<ToDoDTO>>> Get()
        {
            var allToDo = await _todoServices.GetAllToDo();
            return Ok(allToDo);
        }

        // GET - todo by Id
        [HttpGet("getid/{id}")]
        [ResponseCache(CacheProfileName = "10SecDuration")]
        [ProducesResponseType(typeof(ToDoDTO), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ToDoDTO>> Get([FromRoute] int id)
        {
            var toDo = await _todoServices.GetToDo(id);
            return Ok(toDo);
        }

        // POST - create new todo record
        [HttpPost("newRecord")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ToDoDTO), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ToDoDTO>> Create([FromBody] ToDoDTO todoDTO)
        {
            var validationResult = await _validator.ValidateAsync(todoDTO);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var createdToDo = await _todoServices.CreateToDo(todoDTO);
            //return Created("getid/{id}", createdToDo);
            return Ok(createdToDo);
        }

        // PATCH - Update existing record
        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(ToDoDTO), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ToDoDTO>> Update([FromRoute] int id, [FromBody] UpdateDTO toDoDTO)
        {
            var updatedToDoDTO = await _todoServices.UpdateToDo(id, toDoDTO);
            return Ok(updatedToDoDTO);
        }

        // DELETE - Remove one record by id
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ToDoDTO), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ToDoDTO>> Delete([FromRoute] int id)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var deletedDTO = await _todoServices.DeleteToDo(id,userId);
            return Ok(deletedDTO);
        }


        // GET TODO's by logged-in user
        [Authorize(Policy = "GenderPolicy")]
        [HttpGet("/getbyUserId")]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetToDosByUserID()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(id);
            var result = await _todoServices.GetToDoByUserId(userId);
            return Ok(result);
        }

        /* MODEL BINDINGS */
        
        // FromRoute
        [HttpGet("/getbyUserId/route/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUserIdRoute([FromRoute] int userId)
        {
            var result = await _todoServices.GetToDoByUserId(userId);
            return Ok(result);
        }

        // FromQuery
        [HttpGet("/getbyUserId/query/search")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUserIdQuery([FromQuery] int userId)
        {
            var result = await _todoServices.GetToDoByUserId(userId);
            return Ok(result);
        }

        // FromBody
        [HttpPost("/getbyUserId/body")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUserIdBody([FromBody] LoginDTO loginDTO)
        {
            int userId = loginDTO.UserId;
            var result = await _todoServices.GetToDoByUserId(userId);
            return Ok(result);
        }

        // FromForm
        [HttpPost("/getbyUserId/form")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUserIdForm([FromForm] LoginDTO loginDTO)
        {
            int userId = loginDTO.UserId;
            var result = await _todoServices.GetToDoByUserId(userId);
            return Ok(result);
        }

        // FromHeader
        [HttpGet("/getbyUserId/header")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<ToDoDTO>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUserIdHeader([FromHeader(Name = "userId")] int userId)
        {
            var result = await _todoServices.GetToDoByUserId(userId);
            return Ok(result);
        }

        // FromServices
        [HttpGet("/getbyUserId/services")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUserIdServices([FromServices] ILogService _logservice)
        {
            var result = _logservice.LogStatement();
            return Ok(result);
        }

        // Default endpoint
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(string), 200)]
        public ActionResult Default()
        {
            return Ok("You are in Default URL");
        }


        // POST - Login
        [HttpPost("/login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            var user = await _authServices.ValidateUser(loginDTO.UserId);

            if (user == null)
                throw new  NotFoundException($"User with {loginDTO.UserId} Id not found");

            var roleName = await _authServices.GetRole(loginDTO.UserId);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(roleName);
            Console.ResetColor();

            var accessToken = _authServices.GenerateAccessToken(user,roleName);
            var refreshToken = _authServices.GenerateRefreshToken(user);

            var token = new { AccessToken = accessToken, RefreshToken = refreshToken };
            return Ok(token);
        }

        [HttpPost("/refresh")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
           
            var tokenHandler = new JwtSecurityTokenHandler();

            var principle = tokenHandler.ValidateToken(refreshToken, new TokenValidationParameters
            {
                ValidateIssuer = false, // or true if you want
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"])),
                ClockSkew = TimeSpan.Zero

            }, out SecurityToken validatedToken);

            var userId = principle.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await _authServices.ValidateUser(int.Parse(userId));
            var roleName = await _authServices.GetRole(int.Parse(userId));

            var accessToken = _authServices.GenerateAccessToken(user,roleName);
            var newRefreshToken = _authServices.GenerateRefreshToken(user);

            var token = new { AccessToken = accessToken, RefreshToken = newRefreshToken };

            return Ok(token);
        }

    }
}
