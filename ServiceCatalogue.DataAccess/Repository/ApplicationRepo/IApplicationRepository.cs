using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Repository.ApplicationRepo
{
    public interface IApplicationRepository
    {
        Task AddAsync(TblApplication application);
        Task UpdateAsync(TblApplication application);
        Task<Results> DeleteAsync(int id);
        Task<TblApplication?> GetByIdAsync(int id);
        Task<TblApplication?> GetByNameAsync(string name);
        Task<IEnumerable<TblApplication>> GetAllAsync();
        Task<int> GetApplicationsCountAsync();
        Task<IEnumerable<TblApplication>> SearchAsync(ApplicationSearchCriteriaDto criteria); // دالة جديدة
        Task<int> GetApplicationsCountsAsync();
        Task<TblApplication?> GetByNameAndServerIdAsync(string appName, int? serverId);
    }
}
