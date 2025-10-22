using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.Business.DTO;
using ShopSphere.Business.Interfaces;
using ShopSphere.DataAccess.Models;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShopSphere.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AppController : ControllerBase
    {

        private readonly IUserAndAdminServices _userAndAdminServices;

        public AppController(IUserAndAdminServices userAndAdminServices)
        {
            _userAndAdminServices = userAndAdminServices;
        }

        // Demo to check 
        [HttpGet]
        public string Get()
        {
            throw new Exception("New exception");
        }


        // Admin - create new product in DB
        [Authorize(Roles ="Admin")]
        [Route("/create-product")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateProduct(ProductDTO productDTO)
        {
            await _userAndAdminServices.CreateProduct(productDTO);
            return Created();
        }



        // User - add product in cart
        
        [Authorize(Roles = "User")]
        [Route("/add-cart")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddProduct(CartProductDTO cartProductDTO)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (userEmail == null)
                return NotFound("User not found");

            await _userAndAdminServices.AddProduct(cartProductDTO, userEmail);

            return Ok("Product added Successfully");
            
        }


        // User - view their cart
        [Authorize(Roles = "User")]
        [HttpGet]
        [Route("/view-cart")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<IActionResult> ViewCart()
        {
            var userMail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (userMail == null)
            {
                return Unauthorized("User not found");
            }

            var cartlist = await _userAndAdminServices.ViewUserCart(userMail);

            return Ok(cartlist);

        }


        //Get total amount of products added in the cart
        [Authorize(Roles="User")]
        [HttpGet]
        [Route("/view-totalamount")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<IActionResult> GetTotalAmount()
        {

            var userMail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (userMail == null)
            {
                return Unauthorized("User not found");
            }


            var totalAmount = await _userAndAdminServices.TotalAmount(userMail);

            var details = new
            {
                Email = userMail,
                TotalAmount = totalAmount
            };

            return Ok(details);
        }


    }

    
    

}
