using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ServerOsVerRepo
{
    /// <summary>
    /// واجهة Repository لتجريد عمليات الوصول للبيانات الخاصة بـ TblServerOsversion.
    /// يُطبق مبدأ المسؤولية الواحدة (Single Responsibility) وعكس الاعتماد (Dependency Inversion).
    /// </summary>
    public interface IServerOsVersionRepository
    {
        Task AddAsync(TblServerOSVersion entity);
        Task UpdateAsync(TblServerOSVersion entity);
        Task<Results> DeleteAsync(int id);
        Task<TblServerOSVersion?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerOSVersion>> GetAllAsync();
        Task<IEnumerable<TblServerOSVersion>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<bool> IsNameExistsAsync(string name);
        Task<TblServerOSVersion?> GetByNameAsync(string name);
    }
}
