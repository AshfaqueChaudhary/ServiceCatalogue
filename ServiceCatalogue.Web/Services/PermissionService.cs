using ServiceCatalogue.Web.Services;
using System.Text.Json;

namespace ServiceCatalogue.Web.Services
{
    public interface IPermissionService
    {
        Task<UserPermissionsDto> GetUserPermissionsAsync(int userId, int userTypeId);
        Task<PagePermissionDto> GetPagePermissionsAsync(int pageId, int userTypeId);
        Task<bool> HasPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType);
        Task<List<UserTypeDto>> GetUserTypesAsync();
        UserPermissionsDto GetUserPermissionsFromSession(HttpContext context);
    }

    public class PermissionService : IPermissionService
    {
        private readonly ApiService _apiService;
        private readonly ILogger<PermissionService> _logger;

        public PermissionService(ApiService apiService, ILogger<PermissionService> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<UserPermissionsDto> GetUserPermissionsAsync(int userId, int userTypeId)
        {
            try
            {
                var permissions = new UserPermissionsDto
                {
                    UserId = userId,
                    UserTypeId = userTypeId,
                    PagePermissions = new Dictionary<int, PagePermissionDto>()
                };

                // Get user type permissions from API using ApiService
                var userTypePermissions = await _apiService.GetAsync<List<UserPagePermissionDto>>($"api/UserPagePermissions/user-type/{userTypeId}");
                
                foreach (var permission in userTypePermissions ?? new List<UserPagePermissionDto>())
                {
                    permissions.PagePermissions[permission.PageId] = new PagePermissionDto
                    {
                        PageId = permission.PageId,
                        PageName = permission.PageName,
                        CanView = permission.CanView,
                        CanCreate = permission.CanCreate,
                        CanEdit = permission.CanEdit,
                        CanDelete = permission.CanDelete
                    };
                }

                // Override with specific user permissions if any using ApiService
                var userPermissions = await _apiService.GetAsync<List<UserPagePermissionDto>>($"api/UserPagePermissions/user/{userId}");
                
                foreach (var permission in userPermissions ?? new List<UserPagePermissionDto>())
                {
                    permissions.PagePermissions[permission.PageId] = new PagePermissionDto
                    {
                        PageId = permission.PageId,
                        PageName = permission.PageName,
                        CanView = permission.CanView,
                        CanCreate = permission.CanCreate,
                        CanEdit = permission.CanEdit,
                        CanDelete = permission.CanDelete
                    };
                }

                return permissions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user permissions for userId: {UserId}, userTypeId: {UserTypeId}", userId, userTypeId);
                return GetFallbackPermissions(userTypeId);
            }
        }

        public async Task<PagePermissionDto> GetPagePermissionsAsync(int pageId, int userTypeId)
        {
            try
            {
                // Check view permission using ApiService
                var hasViewPermission = await CheckSpecificPermissionAsync(null, userTypeId, pageId, "view");

                return new PagePermissionDto
                {
                    PageId = pageId,
                    CanView = hasViewPermission,
                    CanCreate = await CheckSpecificPermissionAsync(null, userTypeId, pageId, "create"),
                    CanEdit = await CheckSpecificPermissionAsync(null, userTypeId, pageId, "edit"),
                    CanDelete = await CheckSpecificPermissionAsync(null, userTypeId, pageId, "delete")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting page permissions for pageId: {PageId}, userTypeId: {UserTypeId}", pageId, userTypeId);
                return GetFallbackPagePermissions(pageId, userTypeId);
            }
        }

        public async Task<bool> HasPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType)
        {
            try
            {
                return await CheckSpecificPermissionAsync(userId, userTypeId, pageId, permissionType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission for userId: {UserId}, userTypeId: {UserTypeId}, pageId: {PageId}, permissionType: {PermissionType}", 
                    userId, userTypeId, pageId, permissionType);
                return GetFallbackPermissionValue(userTypeId, permissionType);
            }
        }

        private async Task<bool> CheckSpecificPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType)
        {
            try
            {
                // Debug logging to trace the issue
                _logger.LogInformation("CheckSpecificPermissionAsync called with: UserId={UserId}, UserTypeId={UserTypeId}, PageId={PageId}, PermissionType={PermissionType}", 
                    userId, userTypeId, pageId, permissionType);

                // Build the API URL properly - always include both userId and userTypeId when available
                var url = $"api/UserPagePermissions/check-permission?pageId={pageId}&permissionType={permissionType}";
                
                if (userId.HasValue)
                {
                    url += $"&userId={userId}";
                    _logger.LogInformation("Added userId to URL: {UserId}", userId);
                }
                if (userTypeId.HasValue)
                {
                    url += $"&userTypeId={userTypeId}";
                    _logger.LogInformation("Added userTypeId to URL: {UserTypeId}", userTypeId);
                }

                _logger.LogInformation("Complete URL being called: {Url}", url);

                // Use ApiService to call the API - this should fix the permission checking
                var hasPermission = await _apiService.GetAsync<bool>(url);

                _logger.LogInformation("API Response: UserId={UserId}, UserTypeId={UserTypeId}, PageId={PageId}, PermissionType={PermissionType}, HasPermission={HasPermission}", 
                    userId, userTypeId, pageId, permissionType, hasPermission);

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CheckSpecificPermissionAsync: {Message}", ex.Message);
                return GetFallbackPermissionValue(userTypeId, permissionType);
            }
        }

        public async Task<List<UserTypeDto>> GetUserTypesAsync()
        {
            try
            {
                // Use ApiService to get user types
                return await _apiService.GetAsync<List<UserTypeDto>>("api/UserTypes");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user types");
                return GetFallbackUserTypes();
            }
        }

        public UserPermissionsDto GetUserPermissionsFromSession(HttpContext context)
        {
            // Support both capitalization variants to avoid nulls
            var userIdStr = context.Session.GetString("UserID") ?? context.Session.GetString("UserId");
            var userTypeIdStr = context.Session.GetString("UserRole");

            if (int.TryParse(userIdStr, out var userId) && int.TryParse(userTypeIdStr, out var userTypeId))
            {
                return new UserPermissionsDto
                {
                    UserId = userId,
                    UserTypeId = userTypeId,
                    PagePermissions = new Dictionary<int, PagePermissionDto>()
                };
            }

            return new UserPermissionsDto
            {
                PagePermissions = new Dictionary<int, PagePermissionDto>()
            };
        }

        private UserPermissionsDto GetFallbackPermissions(int userTypeId)
        {
            var permissions = new UserPermissionsDto
            {
                UserTypeId = userTypeId,
                PagePermissions = new Dictionary<int, PagePermissionDto>()
            };

            // Fallback role-based permissions - ONLY Super Admin gets fallback permissions
            var canEdit = userTypeId == 1; // Only Super Admin
            var canDelete = userTypeId == 1; // Only Super Admin
            var canCreate = userTypeId == 1; // Only Super Admin
            var canView = userTypeId == 1; // Only Super Admin gets view access as fallback

            // Apply fallback permissions only for Super Admin
            if (userTypeId == 1)
            {
                for (int pageId = 1; pageId <= 50; pageId++) // Extended range to cover all pages
                {
                    permissions.PagePermissions[pageId] = new PagePermissionDto
                    {
                        PageId = pageId,
                        CanView = canView,
                        CanCreate = canCreate,
                        CanEdit = canEdit,
                        CanDelete = canDelete
                    };
                }
            }

            return permissions;
        }

        private PagePermissionDto GetFallbackPagePermissions(int pageId, int userTypeId)
        {
            // ONLY give fallback permissions to Super Admin
            var canEdit = userTypeId == 1;
            var canDelete = userTypeId == 1;
            var canCreate = userTypeId == 1;
            var canView = userTypeId == 1; // Only Super Admin gets view fallback

            return new PagePermissionDto
            {
                PageId = pageId,
                CanView = canView,
                CanCreate = canCreate,
                CanEdit = canEdit,
                CanDelete = canDelete
            };
        }

        private bool GetFallbackPermissionValue(int? userTypeId, string permissionType)
        {
            if (!userTypeId.HasValue) return false;

            // ONLY Super Admin gets fallback permission values
            return permissionType.ToLower() switch
            {
                "view" => userTypeId == 1, // Only Super Admin gets view fallback
                "create" => userTypeId == 1,
                "edit" => userTypeId == 1,
                "delete" => userTypeId == 1,
                _ => false
            };
        }

        private List<UserTypeDto> GetFallbackUserTypes()
        {
            return new List<UserTypeDto>
            {
                new UserTypeDto { Id = 1, TypeName = "Super Admin", IsActive = true },
                new UserTypeDto { Id = 2, TypeName = "Admin", IsActive = true },
                new UserTypeDto { Id = 3, TypeName = "Supervisor", IsActive = true },
                new UserTypeDto { Id = 4, TypeName = "User", IsActive = true }
            };
        }
    }

    // DTOs
    public class UserPermissionsDto
    {
        public int UserId { get; set; }
        public int UserTypeId { get; set; }
        public Dictionary<int, PagePermissionDto> PagePermissions { get; set; } = new();
    }

    public class PagePermissionDto
    {
        public int PageId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    public class UserPagePermissionDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int? UserTypeId { get; set; }
        public string UserTypeName { get; set; } = string.Empty;
        public int PageId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastUpdatedDate { get; set; }
        public string LastUpdatedBy { get; set; } = string.Empty;
    }

    public class UserTypeDto
    {
        public int Id { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastUpdatedDate { get; set; }
        public string LastUpdatedBy { get; set; } = string.Empty;
    }
}