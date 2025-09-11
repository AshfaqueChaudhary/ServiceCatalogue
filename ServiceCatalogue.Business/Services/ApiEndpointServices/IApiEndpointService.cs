using ServiceCatalogue.Business.Dtos.ApiEndpointDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ApiEndpointServices
{
    public interface IApiEndpointService
    {
        Task<ApiEndpointReadDto> CreateAsync(ApiEndpointCreateDto dto);
        Task UpdateAsync(ApiEndpointUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<ApiEndpointReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<ApiEndpointReadDto>> GetAllAsync();
        Task<IEnumerable<ApiEndpointReadDto>> GetByApplicationIdAsync(int applicationId);
        Task<IEnumerable<ApiEndpointReadDto>> SearchAsync(
            string? endpointName = null,
            string? endpointPath = null,
            string? httpMethod = null,
            string? controllerName = null,
            string? actionName = null,
            string? description = null,
            int? applicationId = null,
            bool? isActive = null);
        Task<int> GetCountAsync();
    }
}