using ServiceCatalogue.Business.Services.PageServices;
using ServiceCatalogue.Business.Services.UserPagePermissionServices;
using Microsoft.Extensions.Caching.Memory;

namespace ServiceCatalogue.Api.Middleware
{
    public class ApiPermissionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiPermissionMiddleware> _logger;
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(30); // Cache for 30 minutes

        public ApiPermissionMiddleware(RequestDelegate next, ILogger<ApiPermissionMiddleware> logger, IMemoryCache cache)
        {
            _next = next;
            _logger = logger;
            _cache = cache;
        }

        public async Task InvokeAsync(HttpContext context, IUserPagePermissionService permissionService, IPageService pageService)
        {
            // Only check API paths
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                await _next(context);
                return;
            }

            // Skip certain endpoints
            if (ShouldSkipPermissionCheck(context.Request))
            {
                await _next(context);
                return;
            }

            // Extract user info from headers
            var userInfo = GetUserInfoFromHeaders(context);
            if (userInfo == null)
            {
                _logger.LogWarning("User information not found in API request headers");
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized - User information missing");
                return;
            }

            // Super Admin bypass
            if (userInfo.UserTypeId == 1)
            {
                _logger.LogDebug("Super Admin access granted for API request: {Path}", context.Request.Path);
                await _next(context);
                return;
            }

            // Check permissions
            var hasPermission = await CheckApiPermission(context, permissionService, pageService, userInfo);
            if (!hasPermission)
            {
                _logger.LogWarning("API Permission denied for UserId: {UserId}, UserTypeId: {UserTypeId}, Path: {Path}",
                    userInfo.UserId, userInfo.UserTypeId, context.Request.Path);
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Forbidden - Insufficient permissions");
                return;
            }

            _logger.LogDebug("API Permission granted for UserId: {UserId}, Path: {Path}", userInfo.UserId, context.Request.Path);
            await _next(context);
        }

        private bool ShouldSkipPermissionCheck(HttpRequest request)
        {
            var path = request.Path.Value ?? string.Empty;
            var method = request.Method?.ToUpperInvariant() ?? "GET";

            var skipPaths = new[]
            {
                "/api/auth",
                "/api/health",
                "/api/swagger",
                "/api/userpagepermissions/check-permission",
                "/api/userpagepermissions/user-type/",
                "/api/userpagepermissions/user/"
            };

            // Always skip the above
            if (skipPaths.Any(skip => path.StartsWith(skip, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            // Allow GET requests to Pages endpoints so the UI can build menus and lookups
            if (method == "GET" && path.StartsWith("/api/Pages", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        private UserInfo? GetUserInfoFromHeaders(HttpContext context)
        {
            try
            {
                var userIdHeader = context.Request.Headers["X-User-Id"].FirstOrDefault();
                var userTypeHeader = context.Request.Headers["X-User-Type"].FirstOrDefault();

                if (!string.IsNullOrEmpty(userIdHeader) && !string.IsNullOrEmpty(userTypeHeader))
                {
                    if (int.TryParse(userIdHeader, out var userId) && int.TryParse(userTypeHeader, out var userTypeId))
                    {
                        return new UserInfo { UserId = userId, UserTypeId = userTypeId };
                    }
                }

                // Fallback: Try to get from JWT claims if available
                var userIdClaim = context.User.FindFirst("UserId")?.Value;
                var userTypeClaim = context.User.FindFirst("UserType")?.Value;

                if (!string.IsNullOrEmpty(userIdClaim) && !string.IsNullOrEmpty(userTypeClaim))
                {
                    if (int.TryParse(userIdClaim, out var userId) && int.TryParse(userTypeClaim, out var userTypeId))
                    {
                        return new UserInfo { UserId = userId, UserTypeId = userTypeId };
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting user information from request");
                return null;
            }
        }

        private async Task<bool> CheckApiPermission(
            HttpContext context,
            IUserPagePermissionService permissionService,
            IPageService pageService,
            UserInfo userInfo)
        {
            try
            {
                // Get controller name from path
                var pathSegments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (pathSegments == null || pathSegments.Length < 2)
                {
                    _logger.LogWarning("Invalid API path format: {Path}", context.Request.Path);
                    return true; // Allow if we can't parse the path
                }

                var controllerName = pathSegments[1]; // Skip "api" segment

                // Look up page info (ID and Parent) once
                var (pageId, parentPageId) = await GetPageInfoFromControllerAsync(pageService, controllerName);

                if (pageId == 0)
                {
                    _logger.LogWarning("Page ID not found for controller: {Controller}. Allowing access by default.", controllerName);
                    return true; // Allow if we can't determine the page
                }

                // Get permission type from HTTP method
                var permissionType = GetPermissionTypeFromHttpMethod(context.Request.Method);

                // 1) Check direct page permission
                var hasPermission = await permissionService.HasPermissionAsync(
                    userInfo.UserId,
                    userInfo.UserTypeId,
                    pageId,
                    permissionType);

                // 2) Special handling for GET (lookups/reference endpoints)
                // If GET view to a child page fails, fall back to parent's view permission
                if (!hasPermission && permissionType == "view" && parentPageId.HasValue)
                {
                    var parentHasView = await permissionService.HasPermissionAsync(
                        userInfo.UserId,
                        userInfo.UserTypeId,
                        parentPageId.Value,
                        "view");

                    if (parentHasView)
                    {
                        _logger.LogDebug("Granting GET access to child controller {Controller} via parent page permission {ParentPageId}", controllerName, parentPageId);
                        hasPermission = true;
                    }
                }

                _logger.LogDebug("Permission check result - UserId: {UserId}, UserTypeId: {UserTypeId}, PageId: {PageId}, Permission: {PermissionType}, HasPermission: {HasPermission}",
                    userInfo.UserId, userInfo.UserTypeId, pageId, permissionType, hasPermission);

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking API permission for path: {Path}", context.Request.Path);
                return false; // Deny access on error for security
            }
        }

        private async Task<(int PageId, int? ParentPageId)> GetPageInfoFromControllerAsync(IPageService pageService, string controllerName)
        {
            try
            {
                var normalizedControllerName = controllerName.Replace("Controller", "", StringComparison.OrdinalIgnoreCase);
                var cacheKey = $"PageInfo_Controller_{normalizedControllerName.ToLowerInvariant()}";

                if (_cache.TryGetValue(cacheKey, out (int PageId, int? ParentPageId) cached))
                {
                    return cached;
                }

                var pages = await pageService.GetPagesByControllerAsync(normalizedControllerName);
                var page = pages?.FirstOrDefault(p =>
                    string.Equals(p.Controller, normalizedControllerName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(p.Action, "Index", StringComparison.OrdinalIgnoreCase));

                var result = (page?.Id ?? 0, page?.ParentPageId);

                _cache.Set(cacheKey, result, _cacheExpiration);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving page info for controller: {Controller}", controllerName);
                return (0, null);
            }
        }

        private string GetPermissionTypeFromHttpMethod(string httpMethod)
        {
            return httpMethod.ToUpper() switch
            {
                "GET" => "view",
                "POST" => "create",
                "PUT" => "edit",
                "PATCH" => "edit",
                "DELETE" => "delete",
                _ => "view"
            };
        }

        private class UserInfo
        {
            public int UserId { get; set; }
            public int UserTypeId { get; set; }
        }
    }
}