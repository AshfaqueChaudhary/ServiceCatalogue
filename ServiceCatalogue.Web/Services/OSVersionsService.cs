using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.DataAccess.Models;

namespace ServiceCatalogue.Web.Services
{
    public class OSVersionsService
    {
        private readonly ApiService _apiService;

        public OSVersionsService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<ServerOsVersionReadDto>> GetAllOSVersionsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ServerOsVersionReadDto>>("api/ServerOsVersion");
        }

        public async Task<int> GetOSVersionsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/ServerOsVersion/count");
        }

        public async Task<ServerOsVersionReadDto> GetOSVersionsByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ServerOsVersionReadDto>($"api/ServerOsVersion/{id}");
        }

        public async Task<IEnumerable<ServerOsVersionReadDto>> SearchOSVersionsByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<ServerOsVersionReadDto>>($"api/ServerOsVersion/search/{keyword}");
        }


        public async Task<TblServerOSVersion> CreateOSVersionsAsync(ServerOsVersionCreateDto osVerData)
        {
            return await _apiService.InsertAsync<ServerOsVersionCreateDto, TblServerOSVersion>("api/ServerOsVersion", osVerData);
        }

        public async Task UpdateOSVersionsAsync(ServerOsVersionUpdateDto osVerData)
        {
            await _apiService.UpdateAsync("api/ServerOsVersion", osVerData);
        }

        public async Task DeleteOSVersionsAsync(int id)
        {
            await _apiService.DeleteAsync($"api/ServerOsVersion/{id}");
        }
    }
}
