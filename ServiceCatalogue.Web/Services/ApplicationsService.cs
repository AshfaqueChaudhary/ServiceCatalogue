using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;

namespace ServiceCatalogue.Web.Services
{
    public class ApplicationsService
    {
        private readonly ApiService _apiService;

        public ApplicationsService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<ApplicationReadDto>> GetAllApplicationsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>("api/Application");
        }
        public async Task<int> GetApplicationsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/Application/count");
        }
        public async Task<ApplicationReadDto> GetApplicationByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ApplicationReadDto>($"api/Application/{id}");
        }
        public async Task<IEnumerable<ApplicationReadDto>> SearchApplicationsByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>($"api/Application/search/{keyword}");
        }
        public async Task<TblApplication> CreateApplicationAsync(ApplicationCreateDto applicationData)
        {
            return await _apiService.InsertAsync<ApplicationCreateDto, TblApplication>("api/Application", applicationData);
        }
        public async Task UpdateApplicationAsync(ApplicationUpdateDto applicationData)
        {
            await _apiService.UpdateAsync("api/Application", applicationData);
        }

        public async Task DeleteApplicationAsync(int id)
        {
            var response = await _apiService.DeleteaAsync($"api/Application/{id}");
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
                        if (json != null && json.TryGetValue("error", out var error))
                        {
                            errorMessage = error; // استخدام الرسالة الداخلية مباشرة
                        }
                        else
                        {
                            errorMessage = errorContent; // الرجوع إلى النص الخام إذا لم يكن هناك حقل error
                        }
                    }
                }
                catch
                {
                    // إذا فشل تحليل الـ JSON، استخدم النص الخام
                }
                throw new HttpRequestException(errorMessage, null, response.StatusCode);
            }
        }

        //for options
        public async Task<IEnumerable<ApplicationTypeReadDto>> GetAllAppTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationTypeReadDto>>("api/ApplicationType");
        }

        public async Task<IEnumerable<VServerViewDto>> GetAllServersAsync()
        {
            return await _apiService.GetAsync<IEnumerable<VServerViewDto>>("api/VServer");
        }

        public async Task<IEnumerable<ApplicationReadDto>> SearchApplicationsAsync(
        string appName = null,
        string appUrl = null,
        int? appPort = null,
        string appPool = null,
        string appDesc = null,
        int? appType = null,
        bool? isServiceOnline = null,
        int? serverId = null,
        string appPhysicalPath = null,
        bool? isActive = null)
        {
            try
            {
                var queryString = new List<string>();

                if (!string.IsNullOrEmpty(appName))
                    queryString.Add($"appName={Uri.EscapeDataString(appName)}");
                if (!string.IsNullOrEmpty(appUrl))
                    queryString.Add($"appUrl={Uri.EscapeDataString(appUrl)}");
                if (appPort.HasValue)
                    queryString.Add($"appPort={appPort}");
                if (!string.IsNullOrEmpty(appPool))
                    queryString.Add($"appPool={Uri.EscapeDataString(appPool)}");
                if (!string.IsNullOrEmpty(appDesc))
                    queryString.Add($"appDesc={Uri.EscapeDataString(appDesc)}");
                if (appType.HasValue)
                    queryString.Add($"appType={appType}");
                if (isServiceOnline.HasValue)
                    queryString.Add($"isServiceOnline={isServiceOnline}");
                if (serverId.HasValue)
                    queryString.Add($"serverId={serverId}");
                if (!string.IsNullOrEmpty(appPhysicalPath))
                    queryString.Add($"appPhysicalPath={Uri.EscapeDataString(appPhysicalPath)}");
                if (isActive.HasValue)
                    queryString.Add($"isActive={isActive}");

                var url = "api/Application/search";
                if (queryString.Any())
                    url += "?" + string.Join("&", queryString);
                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<ApplicationReadDto>(url);
                }
                catch (Exception ex)
                {
                    return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>(url);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform Application search");
                throw; // Re-throw to be handled by the calling code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server ApplicationServerAsync - Unexpected Error: {ex.Message}");
                // For search operations, return empty list instead of throwing
                return new List<ApplicationReadDto>();
            }
        }
    }
}
