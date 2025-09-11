using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.DataAccess.Models;

namespace ServiceCatalogue.Web.Services
{
    public class ServerOwnerService
    {
        private readonly ApiService _apiService;

        public ServerOwnerService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<ServerOwnerReadDto>> GetAllServerOwnersAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ServerOwnerReadDto>>("api/ServerOwner");
        }
        public async Task<int> GetServerOwnerCountAsync()
        {
            return await _apiService.GetAsync<int>("api/ServerOwner/count");
        }
        public async Task<ServerOwnerReadDto> GetServerOwnerByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ServerOwnerReadDto>($"api/ServerOwner/{id}");
        }
        public async Task<IEnumerable<ServerOwnerReadDto>> SearchServerOwnersByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<ServerOwnerReadDto>>($"api/ServerOwner/search/{keyword}");
        }
        public async Task<TblServerOwner> CreateServerOwnerAsync(ServerOwnerCreateDto serverOwnerData)
        {
            return await _apiService.InsertAsync<ServerOwnerCreateDto, TblServerOwner>("api/ServerOwner", serverOwnerData);
        }
        public async Task UpdateServerOwnerAsync(ServerOwnerUpdateDto serverOwnerData)
        {
            await _apiService.UpdateAsync("api/ServerOwner", serverOwnerData);
        }
        public async Task DeleteServerOwnerAsync(int id)
        {
            await _apiService.DeleteAsync($"api/ServerOwner/{id}");
        }
    }
}
