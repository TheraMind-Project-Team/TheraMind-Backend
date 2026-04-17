using DomainLayer.Models;
using System.Linq.Expressions;

namespace DomainLayer.Contracts
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        // CREATE
        Task AddAsync(TEntity entity);

        // READ
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity?> GetByIdAsync(int id);
        Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

        // UPDATE
        void Update(TEntity entity);

        // DELETE
        void Delete(TEntity entity);

        // 🔥 NEW: Include-based query (important for schedules, relations)
        Task<TEntity?> GetByIdWithIncludesAsync(
            int id,
            params Expression<Func<TEntity, object>>[] includes
        );
    }
}