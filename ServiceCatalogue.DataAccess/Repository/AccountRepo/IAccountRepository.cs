using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using System.Linq.Expressions;

namespace ServiceCatalogue.DataAccess.Repository.AccountRepo
{
    public interface IAccountRepository
    {
        Task<TtblAccount> AddAsync(TtblAccount account);
        Task UpdateAsync(TtblAccount account);
        Task<Results> DeleteAsync(int id);
        Task<TtblAccount> GetByIdAsync(int id);
        Task<TtblAccount> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<bool> AnyAsync(Func<TtblAccount, bool> predicate);
        Task<IEnumerable<TtblAccount>> GetAllAsync();
        Task<IEnumerable<TtblAccount>> SearchAsyncByKey(Expression<Func<TtblAccount, bool>> predicate);
        Task<IEnumerable<TtblAccount>> SearchAsync(AccountSearchCriteriaDto criteria);
    }
}
