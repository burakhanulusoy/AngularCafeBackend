namespace Cafe.Application.Contracts.Persistence
{
    public interface IUnitOfWork
    {
        Task<bool> SaveChangesAsync();




    }
}
