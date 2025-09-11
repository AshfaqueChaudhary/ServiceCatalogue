using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;

namespace ServiceCatalogue.Web.Services
{
    public class ServerEnvTypesService
    {
        private readonly ApiService _apiService;

        public ServerEnvTypesService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<TblServerEnvReadDto>> GetAllServerEnvTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblServerEnvReadDto>>("api/TblServerEnv");
        }
        public async Task<int> GetServerEnvTypeCountAsync()
        {
            return await _apiService.GetAsync<int>("api/TblServerEnv/count");
        }
        public async Task<TblServerEnvReadDto> GetServerEnvTypeByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<TblServerEnvReadDto>($"api/TblServerEnv/{id}");
        }
        public async Task<IEnumerable<TblServerEnvReadDto>> SearchServerEnvTypeByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<TblServerEnvReadDto>>($"api/TblServerEnv/search/{keyword}");
        }
        public async Task<TblServerEnvReadDto> CreateServerEnvTypeAsync(TblServerEnvCreateDto serverEnvTypeData)
        {
            return await _apiService.InsertAsync<TblServerEnvCreateDto, TblServerEnvReadDto>("api/TblServerEnv", serverEnvTypeData);
        }
        public async Task UpdateServerEnvTypeAsync(TblServerEnvUpdateDto serverEnvTypeData)
        {
            await _apiService.UpdateAsync("api/TblServerEnv", serverEnvTypeData);
        }
        public async Task DeleteServerEnvTypeAsync(int id)
        {
            await _apiService.DeleteAsync($"api/TblServerEnv/{id}");
        }
    }
}
