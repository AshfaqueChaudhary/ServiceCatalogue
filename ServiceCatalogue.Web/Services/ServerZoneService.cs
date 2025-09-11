using ServiceCatalogue.Business.Dtos.ServerZoneDtos;

namespace ServiceCatalogue.Web.Services
{
    public class ServerZoneService
    {
        private readonly ApiService _apiService;

        public ServerZoneService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<ReadServerZoneDto>> GetAllServerZonesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ReadServerZoneDto>>("api/ServerZone");
        }
        public async Task<int> GetServerZoneCountAsync()
        {
            return await _apiService.GetAsync<int>("api/ServerZone/count");
        }
        public async Task<ReadServerZoneDto> GetServerZoneByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ReadServerZoneDto>($"api/ServerZone/{id}");
        }
        public async Task<IEnumerable<ReadServerZoneDto>> SearchServerZoneByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<ReadServerZoneDto>>($"api/ServerZone/search/{keyword}");
        }
        public async Task<ReadServerZoneDto> CreateServerZoneAsync(CreateServerZoneDto serverZoneData)
        {
            return await _apiService.InsertAsync<CreateServerZoneDto, ReadServerZoneDto>("api/ServerZone", serverZoneData);
        }
        public async Task UpdateServerZoneAsync(UpdateServerZoneDto serverZoneData)
        {
            await _apiService.UpdateAsync("api/ServerZone", serverZoneData);
        }
        public async Task DeleteServerZoneAsync(int id)
        {
            await _apiService.DeleteAsync($"api/ServerZone/{id}");
        }
    }
}
