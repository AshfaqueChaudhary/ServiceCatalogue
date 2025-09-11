using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ServerZoneRepo
{
    public interface IServerZoneRepository
    {
        Task<IEnumerable<TblServerZone>> GetAllAsync();
        Task<TblServerZone?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerZone>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<TblServerZone> CreateAsync(TblServerZone serverZone);
        Task<TblServerZone> GetByNameAsync(string name);
        Task<TblServerZone?> UpdateAsync(TblServerZone serverZone);
        Task<Results> DeleteAsync(int id);
    }

}
