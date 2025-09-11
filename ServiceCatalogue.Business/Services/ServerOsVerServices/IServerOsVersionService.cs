using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerOsVerServices
{
    /// <summary>
    /// واجهة الخدمة التي تُحدد عمليات الأعمال الخاصة بـ Server OS Version.
    /// تتبع مبدأ فصل الواجهات (Interface Segregation) وتُسهل إجراء الاختبارات.
    /// </summary>
    public interface IServerOsVersionService
    {
        Task CreateAsync(ServerOsVersionCreateDto dto);
        Task UpdateAsync(ServerOsVersionUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<ServerOsVersionReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<ServerOsVersionReadDto>> GetAllAsync();
        Task<IEnumerable<ServerOsVersionReadDto>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
    }
}
