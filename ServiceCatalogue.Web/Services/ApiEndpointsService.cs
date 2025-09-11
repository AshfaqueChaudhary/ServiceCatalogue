using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ApiEndpointDtos;
using ServiceCatalogue.Business.Dtos.ApplicationDtos;

namespace ServiceCatalogue.Web.Services
{
    public class ApiEndpointsService
    {
        private readonly ApiService _apiService;

        public ApiEndpointsService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<ApiEndpointReadDto>> GetAllApiEndpointsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApiEndpointReadDto>>("api/ApiEndpoint");
        }

        public async Task<int> GetApiEndpointsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/ApiEndpoint/count");
        }

        public async Task<ApiEndpointReadDto> GetApiEndpointByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ApiEndpointReadDto>($"api/ApiEndpoint/{id}");
        }

        public async Task<IEnumerable<ApiEndpointReadDto>> GetApiEndpointsByApplicationAsync(int applicationId)
        {
            return await _apiService.GetAsync<IEnumerable<ApiEndpointReadDto>>($"api/ApiEndpoint/application/{applicationId}");
        }

        public async Task<TblApiEndpoint> CreateApiEndpointAsync(ApiEndpointCreateDto apiEndpointData)
        {
            return await _apiService.InsertAsync<ApiEndpointCreateDto, TblApiEndpoint>("api/ApiEndpoint", apiEndpointData);
        }

        public async Task UpdateApiEndpointAsync(ApiEndpointUpdateDto apiEndpointData)
        {
            await _apiService.UpdateAsync("api/ApiEndpoint", apiEndpointData);
        }

        public async Task DeleteApiEndpointAsync(int id)
        {
            await _apiService.DeleteAsync($"api/ApiEndpoint/{id}");
        }

        public async Task<IEnumerable<ApiEndpointReadDto>> SearchApiEndpointsAsync(
            string? endpointName = null,
            string? endpointPath = null,
            string? httpMethod = null,
            string? controllerName = null,
            string? actionName = null,
            string? description = null,
            int? applicationId = null,
            bool? isActive = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(endpointName))
                    queryParams.Add($"endpointName={Uri.EscapeDataString(endpointName)}");
                if (!string.IsNullOrEmpty(endpointPath))
                    queryParams.Add($"endpointPath={Uri.EscapeDataString(endpointPath)}");
                if (!string.IsNullOrEmpty(httpMethod))
                    queryParams.Add($"httpMethod={Uri.EscapeDataString(httpMethod)}");
                if (!string.IsNullOrEmpty(controllerName))
                    queryParams.Add($"controllerName={Uri.EscapeDataString(controllerName)}");
                if (!string.IsNullOrEmpty(actionName))
                    queryParams.Add($"actionName={Uri.EscapeDataString(actionName)}");
                if (!string.IsNullOrEmpty(description))
                    queryParams.Add($"description={Uri.EscapeDataString(description)}");
                if (applicationId.HasValue)
                    queryParams.Add($"applicationId={applicationId}");
                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/ApiEndpoint/search{queryString}";

                Console.WriteLine($"ApiEndpointsService - Calling search endpoint: {endpoint}");

                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<ApiEndpointReadDto>(endpoint);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetSearchWithStructuredResponseAsync failed: {ex.Message}");
                    var response = await _apiService.GetAsync<object>(endpoint);

                    var jsonElement = (System.Text.Json.JsonElement)response;
                    if (jsonElement.TryGetProperty("data", out var dataElement))
                    {
                        var endpoints = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<ApiEndpointReadDto>>(
                            dataElement.GetRawText(),
                            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return endpoints ?? new List<ApiEndpointReadDto>();
                    }
                    return new List<ApiEndpointReadDto>();
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform API endpoint search");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ApiEndpointsService SearchApiEndpointsAsync - Unexpected Error: {ex.Message}");
                return new List<ApiEndpointReadDto>();
            }
        }

        // Get API applications (tblApplicationType = 2 for 'Service - API')
        public async Task<IEnumerable<ApplicationReadDto>> GetApiApplicationsAsync()
        {
            var allApplications = await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>("api/Application");
            return allApplications.Where(a => a.AppTypeId == 2); // Filter for Service - API applications
        }

        // Get all applications for dropdown options
        public async Task<IEnumerable<ApplicationReadDto>> GetAllApplicationsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>("api/Application");
        }
    }
}