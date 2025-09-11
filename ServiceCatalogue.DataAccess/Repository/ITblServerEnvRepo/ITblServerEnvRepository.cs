using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using System.Linq.Expressions;

namespace ServiceCatalogue.DataAccess.Repository.ITblServerEnvRepo
{
    public interface ITblServerEnvRepository
    {
        Task<TblServerEnv> AddAsync(TblServerEnv entity);
        Task<TblServerEnv?> GetByNameAsync(string name, int excludeId = 0);
        Task<TblServerEnv?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerEnv>> GetAllAsync();
        Task<TblServerEnv?> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<bool> UpdateAsync(TblServerEnv entity);
        Task<Results> DeleteAsync(int id);
        Task<IEnumerable<TblServerEnv>> GetByConditionAsync(Expression<Func<TblServerEnv, bool>> predicate);
    }
}
