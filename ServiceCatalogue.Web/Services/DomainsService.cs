using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Dtos.DomainDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;

namespace ServiceCatalogue.Web.Services
{
    public class DomainsService
    {
        private readonly ApiService _apiService;

        public DomainsService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<DomainReadDto>> GetAllDomainsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<DomainReadDto>>("api/Domain");
        }
        public async Task<int> GetDomainsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/Domain/count");
        }
        public async Task<DomainReadDto> GetDomainByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<DomainReadDto>($"api/Domain/{id}");
        }
        public async Task<IEnumerable<DomainReadDto>> SearchDomainsByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<DomainReadDto>>($"api/Domain/search/{keyword}");
        }
        //public async Task<IActionResult> CreateDomainAsync(DomainCreateDto domainData)
        //{
        //    return await _apiService.InsertAsync<DomainCreateDto, IActionResult>("api/Domain", domainData);
        //}

        public async Task<DomainReadDto> CreateDomainAsync(DomainCreateDto domainData)
        {
            return await _apiService.InsertAsync<DomainCreateDto, DomainReadDto>("api/Domain", domainData);
        }
        public async Task UpdateDomainAsync(DomainUpdateDto domainData)
        {
            await _apiService.UpdateAsync("api/Domain", domainData);
        }
        public async Task DeleteDomainAsync(int id)
        {
            await _apiService.DeleteAsync($"api/Domain/{id}");
        }

        //for options
        public async Task<IEnumerable<ApplicationReadDto>> GetAllAppsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>("api/Application");
        }

        public async Task<IEnumerable<VServerViewDto>> GetAllServersAsync()
        {
            return await _apiService.GetAsync<IEnumerable<VServerViewDto>>("api/VServer");
        }
        public async Task<IEnumerable<DomainReadDto>> SearchDomainsAsync(
        string domainName = null,
        string description = null,
        int? serverId = null,
        int? applicationId = null,
        bool? isActive = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(domainName))
                    queryParams.Add($"domainName={Uri.EscapeDataString(domainName)}");
                if (!string.IsNullOrEmpty(description))
                    queryParams.Add($"description={Uri.EscapeDataString(description)}");
                if (serverId.HasValue)
                    queryParams.Add($"serverId={serverId}");
                if (applicationId.HasValue)
                    queryParams.Add($"applicationId={applicationId}");
                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/Domain/search{queryString}";

                Console.WriteLine($"DomainsService - Calling search endpoint: {endpoint}");

                // Use the enhanced search method as requested
                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<DomainReadDto>(endpoint);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetSearchWithStructuredResponseAsync failed: {ex.Message}");
                    // Fallback to regular GetAsync
                    var response = await _apiService.GetAsync<object>(endpoint);

                    // Parse the response to get the data array
                    var jsonElement = (System.Text.Json.JsonElement)response;
                    if (jsonElement.TryGetProperty("data", out var dataElement))
                    {
                        var domains = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<DomainReadDto>>(
                            dataElement.GetRawText(),
                            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return domains ?? new List<DomainReadDto>();
                    }
                    return new List<DomainReadDto>();
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform domain search");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DomainsService SearchDomainsAsync - Unexpected Error: {ex.Message}");
                return new List<DomainReadDto>();
            }
        }

    }
}
