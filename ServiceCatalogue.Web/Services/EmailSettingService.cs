using ServiceCatalogue.Business.Dtos.ConfigurationDtos;
using ServiceCatalogue.Business.Dtos.EmailDtos;

namespace ServiceCatalogue.Web.Services
{
    public class EmailSettingService
    {
        private readonly ApiService _apiService;
        public EmailSettingService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<EmailSettingsReadDto>> GetAllEmailSettingsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<EmailSettingsReadDto>>("api/EmailSettings");
        }
        public async Task<int> GetEmailSettingsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/EmailSettings/count");
        }
        public async Task<EmailSettingsReadDto> GetEmailSettingByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<EmailSettingsReadDto>($"api/EmailSettings/{id}");
        }
        public async Task<IEnumerable<EmailSettingsReadDto>> SearchEmailSettingsByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<EmailSettingsReadDto>>($"api/EmailSettings/search/{keyword}");
        }
        public async Task<EmailSettingsReadDto> CreateEmailSettingAsync(EmailSettingsCreateDto emailSettingData)
        {
            return await _apiService.InsertAsync<EmailSettingsCreateDto, EmailSettingsReadDto>("api/EmailSettings", emailSettingData);
        }
        public async Task UpdateEmailSettingAsync(EmailSettingsUpdateDto emailSettingData)
        {
            await _apiService.UpdateAsync("api/EmailSettings", emailSettingData);
        }
        public async Task DeleteEmailSettingAsync(int id)
        {
            await _apiService.DeleteAsync($"api/EmailSettings/{id}");
        }

        public async Task<IEnumerable<ConfigurationSettingsReadDto>> GetAllConfigurationsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ConfigurationSettingsReadDto>>("api/ConfigurationSettings");
        }

        public async Task<IEnumerable<EmailSettingsReadDto>> SearchEmailSettingsAsync(
            string emailName = null,
            string emp_No = null,
            string emp_Name = null,
            bool? status = null,
            string linkedConfigurations = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(emailName))
                    queryParams.Add($"emailName={Uri.EscapeDataString(emailName)}");
                if (!string.IsNullOrEmpty(emp_No))
                    queryParams.Add($"emp_No={Uri.EscapeDataString(emp_No)}");
                if (!string.IsNullOrEmpty(emp_Name))
                    queryParams.Add($"emp_Name={Uri.EscapeDataString(emp_Name)}");
                if (status.HasValue)
                    queryParams.Add($"status={status}");
                if (!string.IsNullOrEmpty(linkedConfigurations))
                    queryParams.Add($"linkedConfigurations={Uri.EscapeDataString(linkedConfigurations)}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/EmailSettings/search{queryString}";

                Console.WriteLine($"EmailSettingService - Calling search endpoint: {endpoint}");

                // Use the enhanced search method with fallback like Configuration page
                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<EmailSettingsReadDto>(endpoint);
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
                        var emailSettings = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<EmailSettingsReadDto>>(
                            dataElement.GetRawText(),
                            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return emailSettings ?? new List<EmailSettingsReadDto>();
                    }
                    return new List<EmailSettingsReadDto>();
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform email settings search");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EmailSettingService SearchEmailSettingsAsync - Unexpected Error: {ex.Message}");
                return new List<EmailSettingsReadDto>();
            }
        }
    }
}
