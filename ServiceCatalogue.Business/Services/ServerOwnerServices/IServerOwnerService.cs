using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerOwnerServices
{
    /// <summary>
    /// واجهة الخدمة التي تُحدد عمليات الأعمال الخاصة بـ Server Owner.
    /// تتبع مبدأ فصل الواجهات لتسهيل الاختبارات.
    /// </summary>
    public interface IServerOwnerService
    {
        Task CreateAsync(ServerOwnerCreateDto dto);
        Task UpdateAsync(ServerOwnerUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<ServerOwnerReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<ServerOwnerReadDto>> GetAllAsync();
        Task<IEnumerable<ServerOwnerReadDto>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountssAsync();
    }
}
