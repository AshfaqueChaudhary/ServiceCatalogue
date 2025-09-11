using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;

namespace ServiceCatalogue.Web.Services
{
    public class AccountsService
    {
        private readonly ApiService _apiService;

        public AccountsService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<AccountReadDto>> GetAllAccountsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<AccountReadDto>>("api/Accounts");
        }

        public async Task<int> GetAccountsCountAsync()
        {
            return await _apiService.GetAsync<int>("api/Accounts/count");
        }

        public async Task<AccountReadDto> GetAccountByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<AccountReadDto>($"api/Accounts/{id}");
        }

        public async Task<IEnumerable<AccountReadDto>> SearchAccountsByKeywordAsync(string keyword)
        {
            return await _apiService.GetAsync<IEnumerable<AccountReadDto>>($"api/Accounts/search/{keyword}");
        }

        public async Task<AccountReadDto> CreateAccountAsync(AccountCreateDto accountData)
        {
            return await _apiService.InsertAsync<AccountCreateDto, AccountReadDto>("api/Accounts", accountData);
        }

        public async Task UpdateAccountAsync(AccountUpdateDto accountData)
        {
            await _apiService.UpdateAsync("api/Accounts", accountData);
        }

        public async Task DeleteAccountAsync(int id)
        {
            await _apiService.DeleteAsync($"api/Accounts/{id}");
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

        public async Task<IEnumerable<AccountReadDto>> SearchAccountsAsync(
            string name = null,
            string description = null,
            int? serverId = null,
            int? applicationId = null,
            bool? isActive = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(name))
                    queryParams.Add($"name={Uri.EscapeDataString(name)}");
                if (!string.IsNullOrEmpty(description))
                    queryParams.Add($"description={Uri.EscapeDataString(description)}");
                if (serverId.HasValue)
                    queryParams.Add($"serverId={serverId}");
                if (applicationId.HasValue)
                    queryParams.Add($"applicationId={applicationId}");
                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/Accounts/search{queryString}";

                Console.WriteLine($"AccountsService - Calling search endpoint: {endpoint}");

                // Use the enhanced search method as requested
                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<AccountReadDto>(endpoint);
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
                        var accounts = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<AccountReadDto>>(
                            dataElement.GetRawText(),
                            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        return accounts ?? new List<AccountReadDto>();
                    }
                    return new List<AccountReadDto>();
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform account search");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AccountsService SearchAccountsAsync - Unexpected Error: {ex.Message}");
                return new List<AccountReadDto>();
            }
        }
    }
}
