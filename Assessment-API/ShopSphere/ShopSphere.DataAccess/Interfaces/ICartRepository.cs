using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Interfaces
{
    public interface ICartRepository
    {
        Task<IEnumerable<Object>> GetCartProducts(int userId);

        Task<decimal?> GetTotalAmount(int userId);

        Task<Cart?> CheckProduct(int userId, int productId);
    }
}
