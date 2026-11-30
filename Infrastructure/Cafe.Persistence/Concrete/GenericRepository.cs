using Cafe.Application.Contracts.Persistence;
using Cafe.Domain.Entities.Common;
using Cafe.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Cafe.Persistence.Concrete
{
    public class GenericRepository<TEntity>(AppDbContext _context) : IGenericRepository<TEntity> where TEntity : BaseEntity
    {

        private readonly DbSet<TEntity> _table = _context.Set<TEntity>();

        public async Task CreateAsync(TEntity entity)
        {
            await _context.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {

            _context.Remove(entity);


        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _table.AsNoTracking().OrderBy(x => x.CreatedAt).ToListAsync();
        }

        public async Task<List<TEntity>> GetAllAsync(params Expression<Func<TEntity, object>>[] includes)
        {

            IQueryable<TEntity> query = _table.AsNoTracking();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.ToListAsync();
        }

        public async Task<List<TEntity>> GetAllFilterAsync(Expression<Func<TEntity, bool>> filter)
        {

            return await _table.AsNoTracking().Where(filter).ToListAsync();
        }

        public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter, params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _table.AsNoTracking();

            foreach (var include in includes)
                query = query.Include(include);

            return await query.FirstOrDefaultAsync(filter);
        }

        public async Task<TEntity> GetByIdAsync(Guid id)
        {
            return await _table.FindAsync(id);
        }

        public void Update(TEntity entity)
        {
            _table.Update(entity);
        }
    }
}
