using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Business.Dtos.DBObjectDtos;
using ServiceCatalogue.Business.Dtos.DBObjectTypeDtos;

namespace ServiceCatalogue.Web.Services
{
    public class DBObjectsService
    {
        private readonly ApiService _apiService;

        public DBObjectsService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<DBObjectReadDto>> GetAllDBObjectsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<DBObjectReadDto>>("api/DBObject");
        }

        public async Task<IEnumerable<DBObjectReadDto>> GetDBObjectsByApplicationAsync(int applicationId)
        {
            return await _apiService.GetAsync<IEnumerable<DBObjectReadDto>>($"api/DBObject/application/{applicationId}");
        }

        //public async Task<IEnumerable<DBObjectReadDto>> SearchDBObjectsAsync(string? objectName, string? objectType, int? databaseId, int? applicationId, bool? isActive)
        //{
        //    var queryParams = new List<string>();
        //    if (!string.IsNullOrEmpty(objectName)) queryParams.Add($"objectName={objectName}");
        //    if (!string.IsNullOrEmpty(objectType)) queryParams.Add($"objectType={objectType}");
        //    if (databaseId.HasValue) queryParams.Add($"databaseId={databaseId}");
        //    if (applicationId.HasValue) queryParams.Add($"applicationId={applicationId}");
        //    if (isActive.HasValue) queryParams.Add($"isActive={isActive}");

        //    var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        //    return await _apiService.GetAsync<IEnumerable<DBObjectReadDto>>($"api/DBObject/search{queryString}");
        //}

        public async Task<IEnumerable<DBObjectReadDto>> SearchDBObjectsAsync(string? objectName, int? objectTypeId, int? databaseId, int? applicationId, string? schema, string? description, bool? isActive)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrEmpty(objectName)) queryParams.Add($"objectName={objectName}");
            if (objectTypeId.HasValue) queryParams.Add($"objectTypeId={objectTypeId}");
            if (databaseId.HasValue) queryParams.Add($"databaseId={databaseId}");
            if (applicationId.HasValue) queryParams.Add($"applicationId={applicationId}");
            if (!string.IsNullOrEmpty(schema)) queryParams.Add($"schema={schema}");
            if (!string.IsNullOrEmpty(description)) queryParams.Add($"description={description}");
            if (isActive.HasValue) queryParams.Add($"isActive={isActive}");

            var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            return await _apiService.GetAsync<IEnumerable<DBObjectReadDto>>($"api/DBObject/search{queryString}");
        }

        public async Task<int> GetDBObjectsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/DBObject/count");
        }

        public async Task<DBObjectReadDto> GetDBObjectByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<DBObjectReadDto>($"api/DBObject/{id}");
        }

        public async Task<DBObjectReadDto> CreateDBObjectAsync(DBObjectCreateDto dbObjectData)
        {
            return await _apiService.InsertAsync<DBObjectCreateDto, DBObjectReadDto>("api/DBObject", dbObjectData);
        }

        public async Task UpdateDBObjectAsync(DBObjectUpdateDto dbObjectData)
        {
            await _apiService.UpdateAsync("api/DBObject", dbObjectData);
        }

        public async Task DeleteDBObjectAsync(int id)
        {
            await _apiService.DeleteAsync($"api/DBObject/{id}");
        }

        // Helper methods to get related data
        public async Task<IEnumerable<TblDatabaseReadDto>> GetAllDatabasesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblDatabaseReadDto>>("api/TblDatabase");
        }

        public async Task<IEnumerable<ApplicationReadDto>> GetAllApplicationsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>("api/Application");
        }
        public async Task<IEnumerable<DBObjectTypeReadDto>> GetAllDBObjectTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<DBObjectTypeReadDto>>("api/DBObjectType");
        }
    }
}
