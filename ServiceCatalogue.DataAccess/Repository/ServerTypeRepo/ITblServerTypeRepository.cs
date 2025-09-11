using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ServerTypeRepo
{
    public interface ITblServerTypeRepository
    {
        Task<TblServerType> CreateAsync(TblServerType entity);
        Task<TblServerType> UpdateAsync(TblServerType entity);
        Task<Results> DeleteAsync(int id);
        Task<TblServerType?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerType>> GetAllAsync();
        Task<TblServerType> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<IEnumerable<TblServerType>> GetByNameOrKeywordAsync(string keyword);
    }
}
