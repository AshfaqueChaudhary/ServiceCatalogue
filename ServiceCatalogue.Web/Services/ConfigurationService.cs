using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Dtos.ConfigurationDtos;

namespace ServiceCatalogue.Web.Services
{
    public class ConfigurationService
    {
        private readonly ApiService _apiService;

        public ConfigurationService(ApiService apiService)
        {
            _apiService = apiService;
        }
        public async Task<IEnumerable<ConfigurationSettingsReadDto>> GetAllConfigurationsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ConfigurationSettingsReadDto>>("api/ConfigurationSettings");
        }
        public async Task<int> GetConfigurationsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/ConfigurationSettings/count");
        }
        public async Task<ConfigurationSettingsReadDto> GetConfigurationByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<ConfigurationSettingsReadDto>($"api/ConfigurationSettings/{id}");
        }
        public async Task<IEnumerable<ConfigurationSettingsReadDto>> SearchConfigurationsByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<ConfigurationSettingsReadDto>>($"api/ConfigurationSettings/search/{keyword}");
        }
        public async Task<ConfigurationSettingsReadDto> CreateConfigurationAsync(ConfigurationSettingsCreateDto configurationData)
        {
            return await _apiService.InsertAsync<ConfigurationSettingsCreateDto, ConfigurationSettingsReadDto>("api/ConfigurationSettings", configurationData);
        }
        public async Task UpdateConfigurationAsync(ConfigurationSettingsUpdateDto configurationData)
        {
            await _apiService.UpdateAsync("api/ConfigurationSettings", configurationData);
        }
        public async Task DeleteConfigurationAsync(int id)
        {
            await _apiService.DeleteAsync($"api/ConfigurationSettings/{id}");
        }

        //for options
        public async Task<IEnumerable<ApplicationReadDto>> GetAllAppsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ApplicationReadDto>>("api/Application");
        }
        public async Task<IEnumerable<AccountReadDto>> GetAllAccountsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<AccountReadDto>>("api/Accounts");
        }
        public async Task<IEnumerable<EmailSettingsReadDto>> GetAllEmailSettingsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<EmailSettingsReadDto>>("api/EmailSettings");
        }

        //search method with criteria
        //public async Task<IEnumerable<ConfigurationSettingsReadDto>> SearchConfigurationsAsync(
        //    string configurationSettingName = null,
        //    int? accountId = null,
        //    int? applicationId = null,
        //    string senderEmail = null,
        //    string smtpServer = null,
        //    int? smtpPort = null,
        //    string toEmailId = null,
        //    string ccEmailId = null,
        //    string targetStartTime = null,
        //    bool? isActive = null,
        //    string linkedEmails = null)
        //{
        //    var queryParams = new List<string>();

        //    if (!string.IsNullOrEmpty(configurationSettingName))
        //        queryParams.Add($"configurationSettingName={Uri.EscapeDataString(configurationSettingName)}");
        //    if (accountId.HasValue)
        //        queryParams.Add($"accountId={accountId}");
        //    if (applicationId.HasValue)
        //        queryParams.Add($"applicationId={applicationId}");
        //    if (!string.IsNullOrEmpty(senderEmail))
        //        queryParams.Add($"senderEmail={Uri.EscapeDataString(senderEmail)}");
        //    if (!string.IsNullOrEmpty(smtpServer))
        //        queryParams.Add($"smtpServer={Uri.EscapeDataString(smtpServer)}");
        //    if (smtpPort.HasValue)
        //        queryParams.Add($"smtpPort={smtpPort}");
        //    if (!string.IsNullOrEmpty(toEmailId))
        //        queryParams.Add($"toEmailId={Uri.EscapeDataString(toEmailId)}");
        //    if (!string.IsNullOrEmpty(ccEmailId))
        //        queryParams.Add($"ccEmailId={Uri.EscapeDataString(ccEmailId)}");
        //    if (!string.IsNullOrEmpty(targetStartTime))
        //        queryParams.Add($"targetStartTime={Uri.EscapeDataString(targetStartTime)}");
        //    if (isActive.HasValue)
        //        queryParams.Add($"isActive={isActive}");
        //    if (!string.IsNullOrEmpty(linkedEmails))
        //        queryParams.Add($"linkedEmails={Uri.EscapeDataString(linkedEmails)}");

        //    var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";

        //    return await _apiService.GetAsync<IEnumerable<ConfigurationSettingsReadDto>>($"api/ConfigurationSettings/search{queryString}");
        //}

        //public async Task<IEnumerable<ConfigurationSettingsReadDto>> SearchConfigurationsAsync(
        //string configurationSettingName = null,
        //int? accountId = null,
        //int? applicationId = null,
        //string senderEmail = null,
        //string smtpServer = null,
        //int? smtpPort = null,
        //string toEmailId = null,
        //string ccEmailId = null,
        //string targetStartTime = null,
        //bool? isActive = null,
        //string linkedEmails = null)
        //{
        //    try
        //    {
        //        var queryParams = new List<string>();

        //        if (!string.IsNullOrEmpty(configurationSettingName))
        //            queryParams.Add($"configurationSettingName={Uri.EscapeDataString(configurationSettingName)}");
        //        if (accountId.HasValue)
        //            queryParams.Add($"accountId={accountId}");
        //        if (applicationId.HasValue)
        //            queryParams.Add($"applicationId={applicationId}");
        //        if (!string.IsNullOrEmpty(senderEmail))
        //            queryParams.Add($"senderEmail={Uri.EscapeDataString(senderEmail)}");
        //        if (!string.IsNullOrEmpty(smtpServer))
        //            queryParams.Add($"smtpServer={Uri.EscapeDataString(smtpServer)}");
        //        if (smtpPort.HasValue)
        //            queryParams.Add($"smtpPort={smtpPort}");
        //        if (!string.IsNullOrEmpty(toEmailId))
        //            queryParams.Add($"toEmailId={Uri.EscapeDataString(toEmailId)}");
        //        if (!string.IsNullOrEmpty(ccEmailId))
        //            queryParams.Add($"ccEmailId={Uri.EscapeDataString(ccEmailId)}");
        //        if (!string.IsNullOrEmpty(targetStartTime))
        //            queryParams.Add($"targetStartTime={Uri.EscapeDataString(targetStartTime)}");
        //        if (isActive.HasValue)
        //            queryParams.Add($"isActive={isActive}");
        //        if (!string.IsNullOrEmpty(linkedEmails))
        //            queryParams.Add($"linkedEmails={Uri.EscapeDataString(linkedEmails)}");

        //        var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
        //        var endpoint = $"api/ConfigurationSettings/search{queryString}";

        //        // Use the generic search method
        //        return await _apiService.GetSearchAsync<ConfigurationSettingsReadDto>(endpoint);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"SearchConfigurationsAsync Error: {ex.Message}");
        //        throw;
        //    }
        //}

        // Update the SearchConfigurationsAsync method
        //public async Task<IEnumerable<ConfigurationSettingsReadDto>> SearchConfigurationsAsync(
        //    string configurationSettingName = null,
        //    int? accountId = null,
        //    int? applicationId = null,
        //    string senderEmail = null,
        //    string smtpServer = null,
        //    int? smtpPort = null,
        //    string toEmailId = null,
        //    string ccEmailId = null,
        //    string targetStartTime = null,
        //    bool? isActive = null,
        //    string linkedEmails = null)
        //{
        //    try
        //    {
        //        var queryParams = new List<string>();

        //        if (!string.IsNullOrEmpty(configurationSettingName))
        //            queryParams.Add($"configurationSettingName={Uri.EscapeDataString(configurationSettingName)}");
        //        if (accountId.HasValue)
        //            queryParams.Add($"accountId={accountId}");
        //        if (applicationId.HasValue)
        //            queryParams.Add($"applicationId={applicationId}");
        //        if (!string.IsNullOrEmpty(senderEmail))
        //            queryParams.Add($"senderEmail={Uri.EscapeDataString(senderEmail)}");
        //        if (!string.IsNullOrEmpty(smtpServer))
        //            queryParams.Add($"smtpServer={Uri.EscapeDataString(smtpServer)}");
        //        if (smtpPort.HasValue)
        //            queryParams.Add($"smtpPort={smtpPort}");
        //        if (!string.IsNullOrEmpty(toEmailId))
        //            queryParams.Add($"toEmailId={Uri.EscapeDataString(toEmailId)}");
        //        if (!string.IsNullOrEmpty(ccEmailId))
        //            queryParams.Add($"ccEmailId={Uri.EscapeDataString(ccEmailId)}");
        //        if (!string.IsNullOrEmpty(targetStartTime))
        //            queryParams.Add($"targetStartTime={Uri.EscapeDataString(targetStartTime)}");
        //        if (isActive.HasValue)
        //            queryParams.Add($"isActive={isActive}");
        //        if (!string.IsNullOrEmpty(linkedEmails))
        //            queryParams.Add($"linkedEmails={Uri.EscapeDataString(linkedEmails)}");

        //        var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
        //        var endpoint = $"api/ConfigurationSettings/search{queryString}";

        //        Console.WriteLine($"ConfigurationService - Calling search endpoint: {endpoint}");

        //        // Use the new structured response method
        //        return await _apiService.GetSearchWithStructuredResponseAsync<ConfigurationSettingsReadDto>(endpoint);
        //    }
        //    catch (UnauthorizedAccessException)
        //    {
        //        Console.WriteLine("User is not authorized to perform configuration search");
        //        throw; // Re-throw to be handled by the calling code
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        Console.WriteLine($"ConfigurationService SearchConfigurationsAsync - API Error: {ex.Message}");
        //        // Return empty result instead of throwing, allowing the UI to show "no results"
        //        return new List<ConfigurationSettingsReadDto>();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"ConfigurationService SearchConfigurationsAsync - Unexpected Error: {ex.Message}");
        //        // For search operations, return empty list instead of throwing
        //        return new List<ConfigurationSettingsReadDto>();
        //    }
        //}

        public async Task<IEnumerable<ConfigurationSettingsReadDto>> SearchConfigurationsAsync(
        string configurationSettingName = null,
        int? accountId = null,
        int? applicationId = null,
        string senderEmail = null,
        string smtpServer = null,
        int? smtpPort = null,
        string toEmailId = null,
        string ccEmailId = null,
        string targetStartTime = null,
        bool? isActive = null,
        string linkedEmails = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(configurationSettingName))
                    queryParams.Add($"configurationSettingName={Uri.EscapeDataString(configurationSettingName)}");
                if (accountId.HasValue)
                    queryParams.Add($"accountId={accountId}");
                if (applicationId.HasValue)
                    queryParams.Add($"applicationId={applicationId}");
                if (!string.IsNullOrEmpty(senderEmail))
                    queryParams.Add($"senderEmail={Uri.EscapeDataString(senderEmail)}");
                if (!string.IsNullOrEmpty(smtpServer))
                    queryParams.Add($"smtpServer={Uri.EscapeDataString(smtpServer)}");
                if (smtpPort.HasValue)
                    queryParams.Add($"smtpPort={smtpPort}");
                if (!string.IsNullOrEmpty(toEmailId))
                    queryParams.Add($"toEmailId={Uri.EscapeDataString(toEmailId)}");
                if (!string.IsNullOrEmpty(ccEmailId))
                    queryParams.Add($"ccEmailId={Uri.EscapeDataString(ccEmailId)}");
                if (!string.IsNullOrEmpty(targetStartTime))
                    queryParams.Add($"targetStartTime={Uri.EscapeDataString(targetStartTime)}");
                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive}");
                if (!string.IsNullOrEmpty(linkedEmails))
                    queryParams.Add($"linkedEmails={Uri.EscapeDataString(linkedEmails)}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/ConfigurationSettings/search{queryString}";

                Console.WriteLine($"ConfigurationService - Calling search endpoint: {endpoint}");

                // Use the enhanced search method if available, otherwise fallback
                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<ConfigurationSettingsReadDto>(endpoint);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetSearchWithStructuredResponseAsync failed: {ex.Message}");
                    // Fallback to regular GetAsync
                    return await _apiService.GetAsync<IEnumerable<ConfigurationSettingsReadDto>>(endpoint);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform configuration search");
                throw; // Re-throw to be handled by the calling code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ConfigurationService SearchConfigurationsAsync - Unexpected Error: {ex.Message}");
                // For search operations, return empty list instead of throwing
                return new List<ConfigurationSettingsReadDto>();
            }
        }
    }
}
