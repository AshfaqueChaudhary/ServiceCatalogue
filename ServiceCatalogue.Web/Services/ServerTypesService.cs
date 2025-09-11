using ServiceCatalogue.Business.Dtos.ServerTypeDto;

namespace ServiceCatalogue.Web.Services
{
    public class ServerTypesService
    {
        private readonly ApiService _apiService;

        public ServerTypesService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<TblServerTypeReadDto>> GetAllServerTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblServerTypeReadDto>>("api/TblServerType");
        }

        public async Task<int> GetServerTypeCountAsync()
        {
            return await _apiService.GetAsync<int>("api/TblServerType/count");
        }

        public async Task<TblServerTypeReadDto> GetServerTypeByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<TblServerTypeReadDto>($"api/TblServerType/{id}");
        }

        public async Task<IEnumerable<TblServerTypeReadDto>> SearchServerTypeByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<TblServerTypeReadDto>>($"api/TblServerType/search/{keyword}");
        }

        public async Task<TblServerTypeReadDto> CreateServerTypeAsync(TblServerTypeCreateDto serverTypeData)
        {
            return await _apiService.InsertAsync<TblServerTypeCreateDto, TblServerTypeReadDto>("api/TblServerType", serverTypeData);
        }

        public async Task UpdateServerTypeAsync(TblServerTypeUpdateDto serverTypeData)
        {
            await _apiService.UpdateAsync("api/TblServerType", serverTypeData);
        }
        public async Task DeleteServerTypeAsync(int id)
        {
            await _apiService.DeleteAsync($"api/TblServerType/{id}");
        }
    }
}
