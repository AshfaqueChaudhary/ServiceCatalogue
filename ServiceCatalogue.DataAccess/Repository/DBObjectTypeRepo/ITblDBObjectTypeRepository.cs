using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.DBObjectTypeRepo
{
    public interface ITblDBObjectTypeRepository
    {
        Task<TblDBObjectType> CreateAsync(TblDBObjectType entity);
        Task<TblDBObjectType> UpdateAsync(TblDBObjectType entity);
        Task<Results> DeleteAsync(int id);
        Task<TblDBObjectType?> GetByIdAsync(int id);
        Task<IEnumerable<TblDBObjectType>> GetAllAsync();
        Task<TblDBObjectType?> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<IEnumerable<TblDBObjectType>> SearchByKeywordAsync(string keyword);
    }
}
