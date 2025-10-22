using ShopSphere.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Interfaces
{
    public interface IUserAndAdminServices
    {
        Task CreateProduct(ProductDTO productDTO);

        Task AddProduct(CartProductDTO cartProductDTO, string email);

        Task<IEnumerable<object>> ViewUserCart(string email);

        Task<decimal?> TotalAmount(string email);
    }
}
