using ServiceCatalogue.Business.Dtos.DBObjectTypeDtos;

namespace ServiceCatalogue.Web.Services
{
    public class DBObjectTypesService
    {
        private readonly ApiService _apiService;

        public DBObjectTypesService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<DBObjectTypeReadDto>> GetAllDBObjectTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<DBObjectTypeReadDto>>("api/DBObjectType");
        }

        public async Task<DBObjectTypeReadDto> GetDBObjectTypeByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<DBObjectTypeReadDto>($"api/DBObjectType/{id}");
        }

        public async Task<IEnumerable<DBObjectTypeReadDto>> SearchDBObjectTypesAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<DBObjectTypeReadDto>>($"api/DBObjectType/search/{keyword}");
        }

        public async Task<int> GetDBObjectTypesCountAsync()
        {
            return await _apiService.GetAsync<int>("api/DBObjectType/count");
        }

        public async Task<DBObjectTypeReadDto> CreateDBObjectTypeAsync(DBObjectTypeCreateDto dbObjectTypeData)
        {
            return await _apiService.InsertAsync<DBObjectTypeCreateDto, DBObjectTypeReadDto>("api/DBObjectType", dbObjectTypeData);
        }

        public async Task UpdateDBObjectTypeAsync(DBObjectTypeUpdateDto dbObjectTypeData)
        {
            await _apiService.UpdateAsync("api/DBObjectType", dbObjectTypeData);
        }

        public async Task DeleteDBObjectTypeAsync(int id)
        {
            await _apiService.DeleteAsync($"api/DBObjectType/{id}");
        }
    }
}
