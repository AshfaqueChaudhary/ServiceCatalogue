using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.ApplicationServices
{
    public interface IApplicationService
    {
        Task AddAsync(ApplicationCreateDto dto);
        Task UpdateAsync(ApplicationUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<ApplicationReadDto?> GetByIdAsync(int id);
        Task<ApplicationReadDto?> GetByNameAsync(string name);
        Task<IEnumerable<ApplicationReadDto>> GetAllAsync();
        Task<int> GetApplicationsCountAsync();
        Task<int> GetApplicationsCounstAsync();
        Task<IEnumerable<ApplicationReadDto>> SearchAsync(ApplicationSearchCriteriaDto criteria); // دالة جديدة
    }
}
