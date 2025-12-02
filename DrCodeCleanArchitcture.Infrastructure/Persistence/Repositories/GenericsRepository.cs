using DrCodeCleanArchitcture.Core.Dependencies;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DrCodeCleanArchitcture.Infrastructure.Persistence.Repositories
{
    public class GenericsRepository<TEntity> : IGenericRepositories<TEntity> where TEntity : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public async Task AddAsync(TEntity entity)
        {
             await _dbSet.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> condition)
        {
            return await _dbSet.Where(condition).AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(Expression< Func<TEntity, bool>>? condition)
        {
            return await _dbSet.Where(condition).AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            if(id == null)
            {
                return null;
            }

            return await _dbSet.FindAsync(id);  
        }

        public async Task<int> SaveChangeAsync()
        {
          return  await _context.SaveChangesAsync();
        }

        public void Update(TEntity entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached) 
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Update(entity);
        }
    }
}
