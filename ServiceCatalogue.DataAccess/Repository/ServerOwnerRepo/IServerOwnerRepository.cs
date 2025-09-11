using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ServerOwnerRepo
{
    /// <summary>
    /// واجهة Repository لتجريد عمليات الوصول للبيانات الخاصة بـ TblServerOwner.
    /// تتبع مبدأ المسؤولية الواحدة وعكس الاعتماد.
    /// </summary>
    public interface IServerOwnerRepository
    {
        Task AddAsync(TblServerOwner entity);
        Task UpdateAsync(TblServerOwner entity);
        Task<Results> DeleteAsync(int id);
        Task<TblServerOwner?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerOwner>> GetAllAsync();
        Task<IEnumerable<TblServerOwner>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<TblServerOwner?> GetByNameAsync(string name);
    }
}
