using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T> GetByID(int id);

        Task AddAsync(T entity);

        Task Update(T entity);

        void Delete(T entity);

        Task Save();


    }
}
