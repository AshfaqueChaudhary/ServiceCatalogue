using ServiceCatalogue.Web.Models.Dtos;
using BusinessPageDtos = ServiceCatalogue.Business.Dtos.PageDtos;

namespace ServiceCatalogue.Web.Services
{
    public class PageService
    {
        private readonly ApiService _apiService;

        public PageService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<BusinessPageDtos.PageReadDto>> GetAllPagesAsync()
        {
            return await _apiService.GetAsync<IEnumerable<BusinessPageDtos.PageReadDto>>("api/Pages");
        }

        public async Task<BusinessPageDtos.PageReadDto?> GetPageByIdAsync(int id)
        {
            return await _apiService.GetByIdAsync<BusinessPageDtos.PageReadDto>($"api/Pages/{id}");
        }

        public async Task<BusinessPageDtos.PageReadDto> CreatePageAsync(BusinessPageDtos.PageCreateDto pageDto)
        {
            return await _apiService.InsertAsync<BusinessPageDtos.PageCreateDto, BusinessPageDtos.PageReadDto>("api/Pages", pageDto);
        }

        public async Task UpdatePageAsync(BusinessPageDtos.PageUpdateDto pageDto)
        {
            await _apiService.UpdateAsync("api/Pages", pageDto);
        }

        public async Task DeletePageAsync(int id)
        {
            await _apiService.DeleteAsync($"api/Pages/{id}");
        }

        public async Task<List<BusinessPageDtos.PageDropdownDto>> GetPagesForDropdownAsync()
        {
            return await _apiService.GetAsync<List<BusinessPageDtos.PageDropdownDto>>("api/Pages/dropdown");
        }

        public async Task<List<BusinessPageDtos.UserTypePermissionDto>> GetPagePermissionsAsync(int pageId)
        {
            try
            {
                // Get the actual permissions from the API
                var allPermissions = await _apiService.GetAsync<List<BusinessPageDtos.UserTypePermissionDto>>($"api/Pages/{pageId}/permissions");

                // Filter out Super Admin permissions (userTypeId = 1) since they shouldn't be managed
                var configurablePermissions = allPermissions.Where(p => p.UserTypeId != 1).ToList();
                // Get the actual permissions from the API
                return configurablePermissions;
            }
            catch (Exception)
            {
                // Return empty list if no permissions found
                return new List<BusinessPageDtos.UserTypePermissionDto>();
            }
        }

        //public async Task SavePagePermissionsAsync(PagePermissionsDto permissionsDto)
        //{
        //    // Convert the PagePermissionsDto to List<UserTypePermissionDto> for the API
        //    var userTypePermissions = permissionsDto.UserTypePermissions.Select(utp => new
        //    {
        //        UserTypeId = utp.UserTypeId,
        //        UserTypeName = utp.UserTypeName,
        //        CanView = utp.CanView,
        //        CanCreate = utp.CanCreate,
        //        CanEdit = utp.CanEdit,
        //        CanDelete = utp.CanDelete
        //    }).ToList();

        //    await _apiService.InsertAsync<object, object>($"api/Pages/{permissionsDto.PageId}/permissions", userTypePermissions);
        //}

        public async Task SavePagePermissionsAsync(PagePermissionsDto permissionsDto)
        {
            // Filter out Super Admin permissions from the request
            var configurablePermissions = permissionsDto.UserTypePermissions
                .Where(utp => utp.UserTypeId != 1)
                .Select(utp => new
                {
                    UserTypeId = utp.UserTypeId,
                    UserTypeName = utp.UserTypeName,
                    CanView = utp.CanView,
                    CanCreate = utp.CanCreate,
                    CanEdit = utp.CanEdit,
                    CanDelete = utp.CanDelete
                }).ToList();

            await _apiService.InsertAsync<object, object>($"api/Pages/{permissionsDto.PageId}/permissions", configurablePermissions);
        }

        public async Task<IEnumerable<BusinessPageDtos.PageReadDto>> SearchPagesAsync(
            string? pageName = null,
            string? pageController = null,
            string? pageAction = null,
            string? parentPage = null,
            bool? isMainMenu = null,
            bool? isActive = null,
            string? description = null,
            int? parentPageId = null,
            string? iconClass = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(pageName))
                    queryParams.Add($"pageName={Uri.EscapeDataString(pageName)}");
                if (!string.IsNullOrEmpty(pageController))
                    queryParams.Add($"pageController={Uri.EscapeDataString(pageController)}");
                if (!string.IsNullOrEmpty(pageAction))
                    queryParams.Add($"pageAction={Uri.EscapeDataString(pageAction)}");
                if (!string.IsNullOrEmpty(parentPage))
                    queryParams.Add($"parentPage={Uri.EscapeDataString(parentPage)}");
                if (isMainMenu.HasValue)
                    queryParams.Add($"isMainMenu={isMainMenu}");
                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive}");
                if (!string.IsNullOrEmpty(description))
                    queryParams.Add($"description={Uri.EscapeDataString(description)}");
                if (parentPageId.HasValue)
                    queryParams.Add($"parentPageId={parentPageId}");
                if (!string.IsNullOrEmpty(iconClass))
                    queryParams.Add($"iconClass={Uri.EscapeDataString(iconClass)}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/Pages/search{queryString}";

                Console.WriteLine($"PageService - Calling search endpoint: {endpoint}");

                // Use the enhanced search method if available, otherwise fallback
                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<BusinessPageDtos.PageReadDto>(endpoint);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"GetSearchWithStructuredResponseAsync failed: {ex.Message}");
                    // Fallback to regular GetAsync
                    return await _apiService.GetAsync<IEnumerable<BusinessPageDtos.PageReadDto>>(endpoint);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform page search");
                throw; // Re-throw to be handled by the calling code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PageService SearchPagesAsync - Unexpected Error: {ex.Message}");
                // For search operations, return empty list instead of throwing
                return new List<BusinessPageDtos.PageReadDto>();
            }
        }
    }
}