using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Repository.ServersServices
{
    public interface IServerRepository
    {
        Task<TblServer> CreateAsync(TblServer server);
        Task<TblServer?> GetByIdAsync(int id);
        Task<IEnumerable<TblServer>> GetAllAsync();
        Task<TblServer?> UpdateAsync(TblServer server);
        Task<Results> DeleteAsync(int id);
        Task<TblServer?> GetByNameAsync(string name); // دالة البحث بالاسم
        Task<int> GetCountAsync(); // دالة عدد السيرفرات
        Task<int> GetCountsAsync(); // دالة عدد السيرفرات
        Task<IEnumerable<TblServer>> SearchAsync(ServerSearchCriteriaDto criteria); // دالة جديدة

    }
}
