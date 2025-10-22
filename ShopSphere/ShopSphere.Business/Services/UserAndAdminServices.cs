using AutoMapper;
using ShopSphere.Business.DTO;
using ShopSphere.Business.Interfaces;
using ShopSphere.DataAccess.Interfaces;
using ShopSphere.DataAccess.Models;
using ShopSphere.DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Services
{
    public class UserAndAdminServices : IUserAndAdminServices
    {
        private readonly IGenericRepository<User> _userGenericRepository;
        private readonly IGenericRepository<Product> _productGenericRepository;
        private readonly IGenericRepository<Cart> _cartGenericRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;

        public UserAndAdminServices(IGenericRepository<User> userGenericRepository, IGenericRepository<Product> productGenericRepository, IMapper mapper, IUserRepository userRepository, IGenericRepository<Cart> cartGenericRepository, ICartRepository cartRepository)
        {
            _userGenericRepository = userGenericRepository;
            _productGenericRepository = productGenericRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _cartGenericRepository = cartGenericRepository;
            _cartRepository = cartRepository;
        }


        // Create new product in DB
        public async Task CreateProduct(ProductDTO productDTO)
        {

            var product = _mapper.Map<Product>(productDTO);

            await _productGenericRepository.AddAsync(product);

            Console.WriteLine("Product added");
        }


        // Add Product into cart
        public async Task AddProduct(CartProductDTO cartProductDTO, string email)
        {
            var user = await _userRepository.GetUser(email);

            if (user == null)
                throw new Exception("User not found");

            var userId = user.UserId;

            var cart = new Cart
            {
                UserId = userId,
                ProductId = cartProductDTO.ProductId,
                Quantity = cartProductDTO.Quantity,
            };

            var currentProduct =await _productGenericRepository.GetByID(cartProductDTO.ProductId);
            var currentStock = currentProduct.Stock;

            // Stock validation
            if (currentStock <= 0)
            {
                throw new Exception("Out of stock");
            }

            if (currentStock<cartProductDTO.Quantity)
            {
                throw new Exception("Stock is available less than your requirement");
            }
            
            // Stock updation on DB depends upon user Quantity
            currentProduct.Stock = currentStock - cartProductDTO.Quantity;

            await _productGenericRepository.Update(currentProduct);


            /* If product already exist in cart update quantity only */

            //var product = await _cartRepository.CheckProduct(userId, cartProductDTO.ProductId);

            //if (product != null)
            //{
            //    product.Quantity += cartProductDTO.Quantity;
            //    _cartGenericRepository.Update(product);
            //    return;
            //}


            await _cartGenericRepository.AddAsync(cart);
            await _cartGenericRepository.Save();




        }


        // Get all products added in the cart
        public async Task<IEnumerable<object>> ViewUserCart(string email)
        {
            var user = await _userRepository.GetUser(email);

            if (user == null)
                throw new Exception("User not found");
            var userId = user.UserId;

            var productList = await _cartRepository.GetCartProducts(userId);

            return productList;

        }


        // Get Total amount of all products in cart
        public async Task<decimal?> TotalAmount(string email)
        {
            var user = await _userRepository.GetUser(email);

            if (user == null)
                throw new Exception("User not found");
            var userId = user.UserId;

            var totalCartAmount = await _cartRepository.GetTotalAmount(userId);

            return totalCartAmount;

        }
    }
}
