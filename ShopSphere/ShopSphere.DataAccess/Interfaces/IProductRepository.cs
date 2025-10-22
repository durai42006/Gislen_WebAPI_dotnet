using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Interfaces
{
    public interface IProductRepository
    {
        Task<int> GetStockCount(int ProductID);


    }
}
