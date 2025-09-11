using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;

namespace ServiceCatalogue.Web.Services
{
    public class DatabaseService
    {
        private readonly ApiService _apiService;

        public DatabaseService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<TblDatabaseReadDto>> GetAllDatabasesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblDatabaseReadDto>>("api/TblDatabase");
        }
        public async Task<int> GetDatabasesCountAsync()
        {
            return await _apiService.GetAsync<int>("api/TblDatabase/count");
        }
        public async Task<TblDatabaseReadDto> GetDatabaseByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<TblDatabaseReadDto>($"api/TblDatabase/{id}");
        }
        public async Task<IEnumerable<TblDatabaseReadDto>> SearchDatabasesByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<TblDatabaseReadDto>>($"api/TblDatabase/search/{keyword}");
        }
        public async Task<TblDatabaseReadDto> CreateDatabaseAsync(TblDatabaseCreateDto databaseData)
        {
            return await _apiService.InsertAsync<TblDatabaseCreateDto, TblDatabaseReadDto>("api/TblDatabase", databaseData);
        }
        public async Task UpdateDatabaseAsync(TblDatabaseUpdateDto databaseData)
        {
            await _apiService.UpdateAsync("api/TblDatabase", databaseData);
        }
        public async Task DeleteDatabaseAsync(int id)
        {
            var response = await _apiService.DeleteaAsync($"api/TblDatabase/{id}");
            if (!response.IsSuccessStatusCode)
            {
                string errorMessage = "An unexpected error occurred";
                try
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(errorContent))
                    {
                        // تحليل الـ JSON لاستخراج حقل Error
                        var json = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent);
                        if (json != null && json.TryGetValue("Error", out var error))
                        {
                            errorMessage = error; // استخدام الرسالة الداخلية مباشرة
                        }
                        else
                        {
                            errorMessage = errorContent; // الرجوع إلى النص الخام إذا لم يكن هناك حقل Error
                        }
                    }
                }
                catch
                {
                    // إذا فشل تحليل الـ JSON، استخدم النص الخام
                }
                throw new HttpRequestException(errorMessage, null, response.StatusCode);
            }
        }        //for options
        public async Task<IEnumerable<VServerViewDto>> GetAllServersAsync()
        {
            return await _apiService.GetAsync<IEnumerable<VServerViewDto>>("api/VServer");
        }

        public async Task<IEnumerable<TblDatabaseReadDto>> SearchDatabasesAsync(
        string dbName = null,
        string dbDesc = null,
        int? dbTypeId = null,
        int? serverId = null,
        bool? isActive = null,
        bool? dbNeedToMoveToRac = null,
        bool? dbMovedToRac = null)
        {
            try
            {
                var queryString = new List<string>();

                if (!string.IsNullOrEmpty(dbName))
                    queryString.Add($"dbName={Uri.EscapeDataString(dbName)}");
                if (!string.IsNullOrEmpty(dbDesc))
                    queryString.Add($"dbDesc={Uri.EscapeDataString(dbDesc)}");
                if (dbTypeId.HasValue)
                    queryString.Add($"dbTypeId={dbTypeId}");
                if (serverId.HasValue)
                    queryString.Add($"serverId={serverId}");
                if (isActive.HasValue)
                    queryString.Add($"isActive={isActive}");
                if (dbNeedToMoveToRac.HasValue)
                    queryString.Add($"dbNeedToMoveToRac={dbNeedToMoveToRac}");
                if (dbMovedToRac.HasValue)
                    queryString.Add($"dbMovedToRac={dbMovedToRac}");

                var url = "api/TblDatabase/search";
                if (queryString.Any())
                    url += "?" + string.Join("&", queryString);

                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<TblDatabaseReadDto>(url);
                }
                catch (Exception)
                {
                    return await _apiService.GetAsync<IEnumerable<TblDatabaseReadDto>>(url);
                }

            }
            catch (Exception)
            {
                return new List<TblDatabaseReadDto>();
            }
        }
    }
}
