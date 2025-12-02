using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DrCodeCleanArchitcture.Core.Dependencies
{
    public interface IGenericRepositories<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(int id);
        Task<IEnumerable<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? condition);
        Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>>? condition);
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);    
        void Delete(TEntity entity);
        Task<int> SaveChangeAsync();

    }
}
