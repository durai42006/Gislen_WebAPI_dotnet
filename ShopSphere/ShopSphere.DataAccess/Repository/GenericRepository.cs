using Microsoft.EntityFrameworkCore;
using ShopSphere.DataAccess.Context;
using ShopSphere.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.DataAccess.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly MainDbContext _mainDbContext;
        private readonly DbSet<T> _dbSet;   

        public GenericRepository(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
            _dbSet = mainDbContext.Set<T>();    
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByID(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            Console.WriteLine("{0}");
            await _mainDbContext.SaveChangesAsync();
        }

        public async Task Update(T entity)
        {
            _dbSet.Update(entity);
            await _mainDbContext.SaveChangesAsync();
            return;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
            return;
        }

        public async Task Save()
        {
            await _mainDbContext.SaveChangesAsync();
        }
    }
}
