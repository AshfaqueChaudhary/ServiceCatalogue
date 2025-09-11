using ServiceCatalogue.Business.Dtos.PageDtos;
using ServiceCatalogue.Business.Dtos.UserPagePermissionDtos;
using ServiceCatalogue.Business.Services.UserPagePermissionServices;
using ServiceCatalogue.Business.Services.UserTypeServices;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.PageRepo;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services.PageServices
{
    public class PageService : IPageService
    {
        private readonly IPageRepository _pageRepository;
        private readonly IUserPagePermissionService _userPagePermissionService;
        private readonly IUserTypeService _userTypeService;
        private readonly ILogger<PageService> _logger;

        public PageService(IPageRepository pageRepository, IUserPagePermissionService userPagePermissionService, IUserTypeService userTypeService, ILogger<PageService> logger)
        {
            _pageRepository = pageRepository;
            _userPagePermissionService = userPagePermissionService;
            _userTypeService = userTypeService;
            _logger = logger;
        }

        public async Task<IEnumerable<PageReadDto>> GetAllPagesAsync()
        {
            try
            {
                var pages = await _pageRepository.GetAllPagesAsync();
                return pages.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all pages");
                throw;
            }
        }

        public async Task<PageReadDto?> GetPageByIdAsync(int id)
        {
            try
            {
                var page = await _pageRepository.GetPageByIdAsync(id);
                return page != null ? MapToReadDto(page) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting page by id {PageId}", id);
                throw;
            }
        }

        public async Task<PageReadDto> CreatePageAsync(PageCreateDto pageDto)
        {
            try
            {
                // Check if page already exists
                if (await _pageRepository.PageExistsAsync(pageDto.PageName))
                {
                    throw new InvalidOperationException($"Page with name '{pageDto.PageName}' already exists.");
                }

                var page = MapToEntity(pageDto);
                page.CreatedDate = DateTime.UtcNow;

                var createdPage = await _pageRepository.CreatePageAsync(page);
                return MapToReadDto(createdPage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating page {PageName}", pageDto.PageName);
                throw;
            }
        }

        public async Task<Results> UpdatePageAsync(PageUpdateDto pageDto)
        {
            try
            {
                var existingPage = await _pageRepository.GetPageByIdAsync(pageDto.Id);
                if (existingPage == null)
                {
                    return Results.Fail($"Page with ID {pageDto.Id} not found.");
                }

                // Update page properties
                existingPage.PageName = pageDto.PageName;
                existingPage.Controller = pageDto.Controller;
                existingPage.Action = pageDto.Action;
                existingPage.Description = pageDto.Description;
                existingPage.IconClass = pageDto.IconClass;
                existingPage.ParentPageId = pageDto.ParentPageId;
                existingPage.DisplayOrder = pageDto.DisplayOrder;
                existingPage.IsActive = pageDto.IsActive;
                existingPage.IsMainMenu = pageDto.IsMainMenu;
                existingPage.LastUpdatedDate = DateTime.UtcNow;
                existingPage.LastUpdatedBy = pageDto.LastUpdatedBy;

                await _pageRepository.UpdatePageAsync(existingPage);
                return Results.Ok("Page updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating page {PageId}", pageDto.Id);
                return Results.Fail($"Error updating page: {ex.Message}");
            }
        }

        public async Task<Results> DeletePageAsync(int id)
        {
            try
            {
                var page = await _pageRepository.GetPageByIdAsync(id);
                if (page == null)
                {
                    return Results.Fail($"Page with ID {id} not found.");
                }

                await _pageRepository.DeletePageAsync(id);
                return Results.Ok("Page deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting page {PageId}", id);
                return Results.Fail($"Error deleting page: {ex.Message}");
            }
        }

        public async Task<int> GetPagesCountAsync()
        {
            try
            {
                return await _pageRepository.GetPagesCountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting pages count");
                throw;
            }
        }

        public async Task<bool> ExistsAsync(string pageName, int? excludeId = null)
        {
            try
            {
                return await _pageRepository.PageExistsAsync(pageName, excludeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking if page exists {PageName}", pageName);
                throw;
            }
        }

        public async Task<List<PageDropdownDto>> GetPagesForDropdownAsync()
        {
            try
            {
                var pages = await _pageRepository.GetAllPagesAsync();
                return BuildHierarchicalDropdownList(pages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting pages for dropdown");
                throw;
            }
        }

        public async Task<IEnumerable<PageReadDto>> GetPageHierarchyAsync()
        {
            try
            {
                var pages = await _pageRepository.GetAllPagesAsync();
                return pages.OrderBy(p => p.DisplayOrder).Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting page hierarchy");
                throw;
            }
        }

        public async Task<IEnumerable<PageReadDto>> GetMainMenuPagesAsync()
        {
            try
            {
                var pages = await _pageRepository.GetMainMenuPagesAsync();
                return pages.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting main menu pages");
                throw;
            }
        }

        public async Task<IEnumerable<PageReadDto>> GetSettingsMenuPagesAsync()
        {
            try
            {
                var pages = await _pageRepository.GetSettingsMenuPagesAsync();
                return pages.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting settings menu pages");
                throw;
            }
        }

        public async Task<IEnumerable<PageReadDto>> GetPagesByControllerAsync(string controller)
        {
            try
            {
                var pages = await _pageRepository.GetPagesByControllerAsync(controller);
                return pages.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting pages by controller {Controller}", controller);
                throw;
            }
        }

        public async Task<IEnumerable<PageReadDto>> GetChildPagesAsync(int parentPageId)
        {
            try
            {
                var pages = await _pageRepository.GetChildPagesAsync(parentPageId);
                return pages.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting child pages for {ParentPageId}", parentPageId);
                throw;
            }
        }

        public async Task<List<UserTypePermissionDto>> GetPagePermissionsAsync(int pageId)
        {
            try
            {
                _logger.LogInformation("Getting permissions for page {PageId}", pageId);

                // Get all existing permissions for this page
                var existingPermissions = await _userPagePermissionService.GetPermissionsByPageAsync(pageId);

                // Convert to a dictionary for easy lookup by UserTypeId
                var permissionLookup = existingPermissions
                    .Where(p => p.UserTypeId.HasValue)
                    .ToDictionary(p => p.UserTypeId!.Value, p => p);

                // Get all active user types from the database
                var userTypes = await _userTypeService.GetAllUserTypesAsync();
                var activeUserTypes = userTypes.Where(ut => ut.IsActive).ToList();

                var result = new List<UserTypePermissionDto>();

                foreach (var userType in activeUserTypes)
                {
                    if (permissionLookup.TryGetValue(userType.Id, out var permission))
                    {
                        // Permission exists for this user type
                        result.Add(new UserTypePermissionDto
                        {
                            UserTypeId = userType.Id,
                            UserTypeName = userType.TypeName,
                            CanView = permission.CanView,
                            CanCreate = permission.CanCreate,
                            CanEdit = permission.CanEdit,
                            CanDelete = permission.CanDelete
                        });
                    }
                    else
                    {
                        // No permission exists, create default (no permissions)
                        result.Add(new UserTypePermissionDto
                        {
                            UserTypeId = userType.Id,
                            UserTypeName = userType.TypeName,
                            CanView = false,
                            CanCreate = false,
                            CanEdit = false,
                            CanDelete = false
                        });
                    }
                }

                _logger.LogInformation("Retrieved {Count} user type permissions for page {PageId}", result.Count, pageId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting page permissions for {PageId}", pageId);
                throw;
            }
        }

        public async Task<Results> SavePagePermissionsAsync(int pageId, List<UserTypePermissionDto> permissions)
        {
            try
            {
                _logger.LogInformation("Saving permissions for page {PageId}", pageId);

                // First, delete existing permissions for this page (only UserType-based permissions)
                var existingPermissions = await _userPagePermissionService.GetPermissionsByPageAsync(pageId);
                foreach (var existingPermission in existingPermissions.Where(p => p.UserTypeId.HasValue))
                {
                    await _userPagePermissionService.DeletePermissionAsync(existingPermission.Id);
                }

                // Create new permissions (only UserType-based)
                foreach (var permission in permissions)
                {
                    // Only create permission if at least one permission is granted
                    if (permission.CanView || permission.CanCreate || permission.CanEdit || permission.CanDelete)
                    {
                        var createDto = new UserPagePermissionCreateDto
                        {
                            UserId = null, // Always null for role-based permissions
                            UserTypeId = permission.UserTypeId,
                            PageId = pageId,
                            CanView = permission.CanView,
                            CanCreate = permission.CanCreate,
                            CanEdit = permission.CanEdit,
                            CanDelete = permission.CanDelete,
                            IsActive = true,
                            CreatedBy = "System" // You might want to pass the actual user ID here
                        };

                        await _userPagePermissionService.CreatePermissionAsync(createDto);
                    }
                }

                _logger.LogInformation("Successfully saved permissions for page {PageId}", pageId);
                return Results.Ok("Page permissions saved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving page permissions for {PageId}", pageId);
                return Results.Fail($"Error saving page permissions: {ex.Message}");
            }
        }

        public async Task<IEnumerable<PageReadDto>> SearchPagesAsync(PageSearchCriteriaDto criteria)
        {
            try
            {
                var pages = await _pageRepository.SearchPagesAsync(criteria);
                return pages.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching pages");
                throw;
            }
        }

        //controller-to-page mapping implementation

        public async Task<int> GetPageIdByControllerAsync(string controller, string action = "Index")
        {
            try
            {
                var pages = await _pageRepository.GetAllPagesAsync();
                var page = pages?.FirstOrDefault(p =>
                    string.Equals(p.Controller, controller, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(p.Action, action, StringComparison.OrdinalIgnoreCase));

                return page?.Id ?? 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting page ID for controller: {Controller}, action: {Action}", controller, action);
                return 0;
            }
        }

        public async Task<Dictionary<string, int>> GetControllerPageMappingAsync()
        {
            try
            {
                var pages = await _pageRepository.GetAllPagesAsync();
                var mapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                foreach (var page in pages.Where(p => !string.IsNullOrEmpty(p.Controller)))
                {
                    var key = $"{page.Controller}_{page.Action ?? "Index"}";
                    if (!mapping.ContainsKey(key))
                    {
                        mapping[key] = page.Id;
                    }
                }

                return mapping;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting controller-page mapping");
                return new Dictionary<string, int>();
            }
        }

        #region Private Helper Methods

        private List<PageDropdownDto> BuildHierarchicalDropdownList(IEnumerable<Page> pages)
        {
            var result = new List<PageDropdownDto>();
            var pageList = pages.ToList();

            // Add top-level pages first
            var topLevelPages = pageList.Where(p => p.ParentPageId == null).OrderBy(p => p.DisplayOrder);
            foreach (var page in topLevelPages)
            {
                result.Add(new PageDropdownDto
                {
                    Value = page.Id,
                    Text = page.PageName,
                    IsMainMenu = page.IsMainMenu,
                    Level = 0
                });

                AddChildPagesToDropdown(result, pageList, page.Id, 1);
            }

            return result;
        }

        private void AddChildPagesToDropdown(List<PageDropdownDto> result, List<Page> allPages, int parentId, int level)
        {
            var childPages = allPages.Where(p => p.ParentPageId == parentId).OrderBy(p => p.DisplayOrder);
            foreach (var childPage in childPages)
            {
                result.Add(new PageDropdownDto
                {
                    Value = childPage.Id,
                    Text = childPage.PageName,
                    IsMainMenu = childPage.IsMainMenu,
                    Level = level
                });

                AddChildPagesToDropdown(result, allPages, childPage.Id, level + 1);
            }
        }

        private static PageReadDto MapToReadDto(Page page)
        {
            return new PageReadDto
            {
                Id = page.Id,
                PageName = page.PageName,
                Controller = page.Controller,
                Action = page.Action,
                Description = page.Description,
                IconClass = page.IconClass,
                ParentPageId = page.ParentPageId,
                ParentPageName = page.ParentPage?.PageName,
                DisplayOrder = page.DisplayOrder,
                IsActive = page.IsActive,
                IsMainMenu = page.IsMainMenu,
                CreatedDate = page.CreatedDate,
                CreatedBy = page.CreatedBy,
                LastUpdatedDate = page.LastUpdatedDate,
                LastUpdatedBy = page.LastUpdatedBy,
                ChildPagesCount = page.ChildPages?.Count ?? 0,
                PermissionsCount = page.UserPagePermissions?.Count ?? 0
            };
        }

        private static Page MapToEntity(PageCreateDto dto)
        {
            return new Page
            {
                PageName = dto.PageName,
                Controller = dto.Controller,
                Action = dto.Action,
                Description = dto.Description,
                IconClass = dto.IconClass,
                ParentPageId = dto.ParentPageId,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive,
                IsMainMenu = dto.IsMainMenu,
                CreatedBy = dto.CreatedBy
            };
        }

        #endregion
    }
}