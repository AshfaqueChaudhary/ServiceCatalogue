using ServiceCatalogue.Business.Dtos.UserDtos;

namespace ServiceCatalogue.Web.Services
{
    public class UsersService
    {
        private readonly ApiService _apiService;

        public UsersService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            return await _apiService.GetAsync<IEnumerable<UserReadDto>>("api/Users");
        }

        public async Task<UserReadDto?> GetUserByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<UserReadDto>($"api/Users/{id}");
        }

        public async Task<UserReadDto> CreateUserAsync(UserCreateDto createDto)
        {
            return await _apiService.InsertAsync<UserCreateDto, UserReadDto>("api/Users", createDto);
        }

        public async Task UpdateUserAsync(UserUpdateDto updateDto)
        {
            await _apiService.UpdateAsync("api/Users", updateDto);
        }

        public async Task DeleteUserAsync(int id)
        {
            await _apiService.DeleteAsync($"api/Users/{id}");
        }

        public async Task<int> GetUsersCountAsync()
        {
            return await _apiService.GetAsync<int>("api/Users/count");
        }

        public async Task<IEnumerable<UserReadDto>> SearchUsersAsync(
            string? userName = null,
            string? employeeName = null,
            int? typeID = null,
            int? tokenExpiryMinutes = null,
            bool? useActiveDirectoryAuth = null,
            bool? valid = null)
        {
            var queryParams = new List<string>();

            if (!string.IsNullOrEmpty(userName))
                queryParams.Add($"userName={Uri.EscapeDataString(userName)}");
            if (!string.IsNullOrEmpty(employeeName))
                queryParams.Add($"employeeName={Uri.EscapeDataString(employeeName)}");
            if (typeID.HasValue)
                queryParams.Add($"typeID={typeID.Value}");
            if (tokenExpiryMinutes.HasValue)
                queryParams.Add($"tokenExpiryMinutes={tokenExpiryMinutes.Value}");
            if (useActiveDirectoryAuth.HasValue)
                queryParams.Add($"useActiveDirectoryAuth={useActiveDirectoryAuth.Value}");
            if (valid.HasValue)
                queryParams.Add($"valid={valid.Value}");

            var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            return await _apiService.GetAsync<IEnumerable<UserReadDto>>($"api/Users/search{queryString}");
        }
    }
}