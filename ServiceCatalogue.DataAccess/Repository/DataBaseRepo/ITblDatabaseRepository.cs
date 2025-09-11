using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Repository.DataBaseRepo
{
    public interface ITblDatabaseRepository
    {
        Task<TblDatabase> CreateAsync(TblDatabase database);
        Task<TblDatabase> UpdateAsync(TblDatabase database);
        Task<Results> DeleteAsync(int id);
        Task<TblDatabase?> GetByIdAsync(int id);
        Task<IEnumerable<TblDatabase>> GetAllAsync();
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<IEnumerable<TblDatabase>> GetByNameOrKeywordAsync(string name);
        Task<IEnumerable<TblDatabase>> SearchAsync(TblDatabaseSearchCriteriaDto criteria); // دالة جديدة
        Task<TblDatabase?> GetByNameAsync(string name);
        Task<IEnumerable<TblServer>> GetDatabaseServersAsync();

    }
}
