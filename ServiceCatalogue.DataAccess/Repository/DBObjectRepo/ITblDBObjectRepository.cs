using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.DBObjectRepo
{
    public interface ITblDBObjectRepository
    {
        Task<TblDBObject> CreateAsync(TblDBObject entity);
        Task<TblDBObject> UpdateAsync(TblDBObject entity);
        Task<Results> DeleteAsync(int id);
        Task<TblDBObject?> GetByIdAsync(int id);
        Task<IEnumerable<TblDBObject>> GetAllAsync();
        Task<IEnumerable<TblDBObject>> GetByApplicationIdAsync(int applicationId);
        Task<IEnumerable<TblDBObject>> GetByDatabaseIdAsync(int databaseId);
        Task<IEnumerable<TblDBObject>> SearchAsync(string? objectName, int? objectTypeId, int? databaseId, int? applicationId, string? schema, string? description, bool? isActive);
        Task<int> GetCountAsync();
        Task<TblDBObject?> GetByNameAsync(string name);
    }
}