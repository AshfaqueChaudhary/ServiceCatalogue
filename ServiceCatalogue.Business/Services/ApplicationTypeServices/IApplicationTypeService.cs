using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ApplicationTypeServices
{
    public interface IApplicationTypeService
    {
        Task<ApplicationTypeCreateDto> CreateAsync(ApplicationTypeCreateDto dto);
        Task UpdateAsync(ApplicationTypeUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<ApplicationTypeReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<ApplicationTypeReadDto>> GetAllAsync();
        Task<IEnumerable<ApplicationTypeReadDto>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
    }
}
