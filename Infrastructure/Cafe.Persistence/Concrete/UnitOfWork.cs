using Cafe.Application.Contracts.Persistence;
using Cafe.Persistence.Context;

namespace Cafe.Persistence.Concrete
{
    public class UnitOfWork(AppDbContext _context) : IUnitOfWork
    {
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
