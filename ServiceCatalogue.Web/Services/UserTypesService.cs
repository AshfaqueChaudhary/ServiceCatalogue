using ServiceCatalogue.Business.Dtos.UserTypeDtos;
using System.Text.Json;

namespace ServiceCatalogue.Web.Services
{
    public class UserTypesService
    {
        private readonly ApiService _apiService;

        public UserTypesService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<UserTypeReadDto>> GetAllUserTypesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<UserTypeReadDto>>("api/UserTypes");
        }

        public async Task<UserTypeReadDto?> GetUserTypeByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<UserTypeReadDto>($"api/UserTypes/{id}");
        }

        public async Task<UserTypeReadDto> CreateUserTypeAsync(UserTypeCreateDto createDto)
        {
            return await _apiService.InsertAsync<UserTypeCreateDto, UserTypeReadDto>("api/UserTypes", createDto);
        }

        public async Task UpdateUserTypeAsync(UserTypeUpdateDto updateDto)
        {
            await _apiService.UpdateAsync("api/UserTypes", updateDto);
        }

        public async Task DeleteUserTypeAsync(int id)
        {
            await _apiService.DeleteAsync($"api/UserTypes/{id}");
        }

        public async Task<int> GetUserTypesCountAsync()
        {
            return await _apiService.GetAsync<int>("api/UserTypes/count");
        }

        public async Task<IEnumerable<UserTypeReadDto>> SearchUserTypesAsync(string? typeName = null, string? description = null, bool? isActive = null)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrEmpty(typeName))
                queryParams.Add($"typeName={Uri.EscapeDataString(typeName)}");
            if (!string.IsNullOrEmpty(description))
                queryParams.Add($"description={Uri.EscapeDataString(description)}");
            if (isActive.HasValue)
                queryParams.Add($"isActive={isActive.Value}");

            var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            return await _apiService.GetAsync<IEnumerable<UserTypeReadDto>>($"api/UserTypes/search{queryString}");
        }

        public async Task<IEnumerable<ServiceCatalogue.Business.Dtos.UserTypeDtos.UserPagePermissionDto>> GetUserTypePermissionsAsync(int userTypeId)
        {
            // Convert from Business DTO to View DTO for response
            var businessPermissions = await _apiService.GetAsync<IEnumerable<ServiceCatalogue.Business.Dtos.UserTypeDtos.UserPagePermissionDto>>($"api/UserTypes/{userTypeId}/permissions");
            return businessPermissions;
        }

        public async Task<Shared.Response.Results> SetUserTypePermissionsAsync(int userTypeId, List<ServiceCatalogue.Web.Services.UserPagePermissionDto> permissions)
        {
            try
            {
                // Convert View DTOs to Business DTOs for API call
                var businessDtos = permissions.Select(p => new ServiceCatalogue.Business.Dtos.UserTypeDtos.UserPagePermissionDto
                {
                    PageId = p.PageId,
                    PageName = p.PageName,
                    CanView = p.CanView,
                    CanCreate = p.CanCreate,
                    CanEdit = p.CanEdit,
                    CanDelete = p.CanDelete
                }).ToList();

                // Make the API call using the InsertAsync method (POST)
                var result = await _apiService.InsertAsync<List<ServiceCatalogue.Business.Dtos.UserTypeDtos.UserPagePermissionDto>, Shared.Response.Results>($"api/UserTypes/{userTypeId}/permissions", businessDtos);
                return result;
            }
            catch (Exception ex)
            {
                return Shared.Response.Results.Fail($"Failed to save permissions: {ex.Message}");
            }
        }
    }
}