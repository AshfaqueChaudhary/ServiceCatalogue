using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
using ServiceCatalogue.DataAccess.Models;

namespace ServiceCatalogue.Web.Services
{
    public class AppTypesService
    {
        private readonly ApiService _apiService;

        public AppTypesService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<ApplicationTypeReadDto>> GetAllAppTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationTypeReadDto>>("api/ApplicationType");
        }
        public async Task<int> GetAppTypeCountAsync()
        {
            return await _apiService.GetAsync<int>("api/ApplicationType/count");
        }
        public async Task<ApplicationTypeReadDto> GetAppTypeByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ApplicationTypeReadDto>($"api/ApplicationType/{id}");
        }
        public async Task<IEnumerable<ApplicationTypeReadDto>> SearchAppTypeByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationTypeReadDto>>($"api/ApplicationType/search/{keyword}");
        }
        public async Task<TblApplicationType> CreateAppTypeAsync(ApplicationTypeCreateDto appTypeData)
        {
            return await _apiService.InsertAsync<ApplicationTypeCreateDto, TblApplicationType>("api/ApplicationType", appTypeData);
        }
        public async Task UpdateAppTypeAsync(ApplicationTypeUpdateDto appTypeData)
        {
            await _apiService.UpdateAsync("api/ApplicationType", appTypeData);
        }
        public async Task DeleteAppTypeAsync(int id)
        {
            await _apiService.DeleteAsync($"api/ApplicationType/{id}");
        }
    }
}
