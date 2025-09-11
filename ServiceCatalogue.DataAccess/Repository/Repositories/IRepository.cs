using ServiceCatalogue.Shared.Response;
using System.Linq.Expressions;

namespace ServiceCatalogue.DataAccess.Repository.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsAsync(int id); // Changed parameter type if ID is always int
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate); // Useful addition
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);

        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void AddRange(IEnumerable<T> entities);
        void DeleteRange(IEnumerable<T> entities);
        Task<Results> DeleteAsync(int id);
    }
}
