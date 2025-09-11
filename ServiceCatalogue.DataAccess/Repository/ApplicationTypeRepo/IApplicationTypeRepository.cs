using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ApplicationTypeRepo
{
    public interface IApplicationTypeRepository
    {
        Task AddAsync(TblApplicationType entity);
        Task UpdateAsync(TblApplicationType entity);
        Task<Results> DeleteAsync(int id);
        Task<TblApplicationType?> GetByIdAsync(int id);
        Task<IEnumerable<TblApplicationType>> GetAllAsync();
        Task<IEnumerable<TblApplicationType>> GetByNameOrKeywordAsync(string keyword);
        Task<TblApplicationType?> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
    }
}
