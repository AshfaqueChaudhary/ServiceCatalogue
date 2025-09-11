using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ServerOsRepo
{
    public interface ITblServerORepository
    {
        Task AddAsync(TblServerO entity);
        Task<bool> UpdateAsync(TblServerO entity);
        Task<Results> DeleteAsync(int id);
        Task<TblServerO?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerO>> GetAllAsync();
        Task<IEnumerable<TblServerO>> GetByNameOrKeywordAsync(string keyword);
        Task<TblServerO?> GetByNameAsync(string name, int excludeId = 0);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
    }
}
