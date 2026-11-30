using Cafe.Domain.Entities.Common;
using System.Linq.Expressions;

namespace Cafe.Application.Contracts.Persistence
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {

        Task<List<TEntity>> GetAllAsync();
        Task<TEntity> GetByIdAsync(Guid id);
        Task CreateAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<List<TEntity>> GetAllFilterAsync(Expression<Func<TEntity, bool>> filter);
        Task<List<TEntity>> GetAllAsync(params Expression<Func<TEntity, object>>[] includes);


        Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, params Expression<Func<TEntity, object>>[] includes);

    }
}
