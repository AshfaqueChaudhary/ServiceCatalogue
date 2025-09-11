using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerOsDtos;
using ServiceCatalogue.DataAccess.Models;

namespace ServiceCatalogue.Web.Services
{
    public class OSNameService
    {
        private readonly ApiService _apiService;

        public OSNameService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<TblServerODto>> GetAllOSAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblServerODto>>("api/TblServerO");
        }

        public async Task<int> GetOSCountAsync()
        {
            return await _apiService.GetAsync<int>("api/TblServerO/count");
        }

        public async Task<TblServerODto> GetOSByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<TblServerODto>($"api/TblServerO/{id}");
        }

        public async Task<IEnumerable<TblServerODto>> SearchOSByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<TblServerODto>>($"api/TblServerO/search/{keyword}");
        }
        //public async Task<TblServerODto> CreateOSAsync(TblServerOCreateDto osData)
        //{
        //    return await _apiService.InsertAsync<TblServerOCreateDto, TblServerODto>("api/TblServerO", osData);
        //}

        public async Task<TblServerO> CreateOSAsync(TblServerOCreateDto osData)
        {
            return await _apiService.InsertAsync<TblServerOCreateDto, TblServerO>("api/TblServerO", osData);
        }

        public async Task UpdateOSAsync(TblServerOUpdateDto osData)
        {
            await _apiService.UpdateAsync("api/TblServerO", osData);
        }

        public async Task DeleteOSAsync(int id)
        {
            await _apiService.DeleteAsync($"api/TblServerO/{id}");
        }

    }
}
