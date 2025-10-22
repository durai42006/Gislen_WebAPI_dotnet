using ShopSphere.DataAccess.Context;
using ShopSphere.DataAccess.Interfaces;
using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly MainDbContext _mainDbContext;

        public CartRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }

        // Get all products in cart
        public async Task<IEnumerable<object>> GetCartProducts(int userId)
        {
            var cartList =  _mainDbContext.Carts.Where(x=>x.UserId==userId).Select(x=> new
            {
                ProductName = x.Product.ProductName,
                Quantity = x.Quantity,
                UnitPrice = x.Product.ProductPrice,
                LinePrice = x.Quantity * x.Product.ProductPrice,
            }).ToList();

           

            return cartList;
        }


        // Get Total amount
        public async Task<decimal?> GetTotalAmount(int userId)
        {
            var cartList = _mainDbContext.Carts.Where(x => x.UserId == userId).Select(x => new
            {
                ProductName = x.Product.ProductName,
                Quantity = x.Quantity,
                UnitPrice = x.Product.ProductPrice,
                LinePrice = x.Quantity * x.Product.ProductPrice,
            }).ToList();


            decimal? totalPrice=0;

            foreach (var item in cartList)
            {
                totalPrice += item.LinePrice;

            }

            return totalPrice;
        }

        // Get product details if already exist in cart
        public async Task<Cart?> CheckProduct(int userId, int productId)
        {
            var cartProduct = _mainDbContext.Carts.Where(x => x.ProductId == productId && x.UserId == userId).FirstOrDefault();
            return cartProduct;
        }
    }
}
