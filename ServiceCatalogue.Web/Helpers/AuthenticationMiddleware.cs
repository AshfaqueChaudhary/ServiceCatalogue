using ServiceCatalogue.Web.Services;

namespace ServiceCatalogue.Web.Helpers
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;
        private readonly string[] _allowedPaths = {
            "/Auth/Login",
            "/Auth/Logout",
            "/Auth/Unauthorized",
            "/css",
            "/js",
            "/lib",
            "/images",
            "/favicon.ico",
            "/assets",
            // Add special browser/system paths
            "/.well-known",
            "/robots.txt",
            "/sitemap.xml",
            "/manifest.json",
            "/browserconfig.xml"
        };

        //private readonly string[] _apiPaths = {
        //    // Core API endpoints
        //    "/api/",

        //    // AJAX Data Loading Endpoints (GET requests that return JSON)
        //    "/servers/getallservers",
        //    "/servers/getserverscount",
        //    "/servers/getserverbyid",
        //    "/servers/searchservers",
        //    "/applications/getallapplications",
        //    "/applications/getapplicationscount",
        //    "/applications/getapplicationbyid",
        //    "/applications/searchapplications",
        //    "/database/getalldatabases",
        //    "/database/getdatabasescount",
        //    "/database/getdatabasebyid",
        //    "/database/searchdatabases",
        //    "/domains/getalldomains",
        //    "/domains/getdomaincount",
        //    "/domains/getdomainbyid",
        //    "/domains/searchdomains",
        //    "/configurations/getallconfigurations",
        //    "/configurations/getconfigurationscount",
        //    "/configurations/getconfigurationbyid",
        //    "/configurations/searchconfigurations",
        //    "/emailsettings/getallemailsettings",
        //    "/emailsettings/getemailsettingscount",
        //    "/emailsettings/getemailsettingbyid",
        //    "/emailsettings/searchemailsettings",
        //    "/users/getallusers",
        //    "/users/getuserscount",
        //    "/users/getuserbyid",
        //    "/users/searchusers",
        //    "/usertypes/getallusertypes",
        //    "/pages/getallpages",
        //    "/pages/getpagescount",
        //    "/pages/getpagebyid",
        //    "/accounts/getallaccounts",
        //    "/accounts/getaccountcount",
        //    "/home/getdashboarddata",

        //    // CRUD Operations (POST/PUT/DELETE requests that modify data)
        //    "/servers/createserver",
        //    "/servers/updateserver",
        //    "/servers/deleteserver",
        //    "/applications/createapplication",
        //    "/applications/updateapplication",
        //    "/applications/deleteapplication",
        //    "/database/createdatabase",
        //    "/database/updatedatabase",
        //    "/database/deletedatabase",
        //    "/domains/createdomain",
        //    "/domains/updatedomain",
        //    "/domains/deletedomain",
        //    "/configurations/createconfiguration",
        //    "/configurations/updateconfiguration",
        //    "/configurations/deleteconfiguration",
        //    "/emailsettings/createemailsetting",
        //    "/emailsettings/updateemailsetting",
        //    "/emailsettings/deleteemailsetting",
        //    "/users/createuser",
        //    "/users/updateuser",
        //    "/users/deleteuser",
        //    "/pages/createpage",
        //    "/pages/updatepage",
        //    "/pages/deletepage",
        //    "/dbobjects/",
        //    "/emailsetting/",

        //    // Permission System Endpoints
        //    "/pages/getpagepermissions",
        //    "/api/userpagepermissions/check-permission",
        //    "/api/userpagepermissions/user-type/",
        //    "/api/userpagepermissions/user/",
        //};

        private readonly string[] _apiPaths = {
            "/api/",

            // One prefix per page/entity
            "/home/",
            "/servers/",
            "/applications/",
            "/database/",
            "/domains/",
            "/accounts/",
            "/configurations/",
            "/emailsetting/",
            "/users/",
            "/usertypes/",
            "/pages/",
            "/osname/",
            "/osversions/",
            "/servertypes/",
            "/serverenvtypes/",
            "/serverowner/",
            "/serverzone/",
            "/apptypes/",
            "/dbobjects/",
            "/dbobjecttypes/",
            "/apiendpoints/",

            // Permission System Endpoints (if needed)
            "/api/userpagepermissions/check-permission",
            "/api/userpagepermissions/user-type/",
            "/api/userpagepermissions/user/",
        };

        public AuthenticationMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant();
            var method = context.Request.Method;

            bool isAllowedPath = false;
            bool isApiCall = false;

            // Check if it's an allowed path (bypass all checks)
            foreach (var allowedPath in _allowedPaths)
            {
                if (path.StartsWith(allowedPath.ToLowerInvariant()))
                {
                    isAllowedPath = true;
                    break;
                }
            }

            // Check if it's an API call (needs different handling)
            foreach (var apiPath in _apiPaths)
            {
                if (path.StartsWith(apiPath.ToLowerInvariant()) || path.Equals(apiPath.ToLowerInvariant()))
                {
                    isApiCall = true;
                    break;
                }
            }

            if (isAllowedPath)
            {
                await _next(context);
                return;
            }

            // AUTHENTICATION CHECK
            var authService = context.RequestServices.GetService<AuthService>();
            if (authService == null)
            {
                if (isApiCall)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }
                context.Response.Redirect("/Auth/Login");
                return;
            }

            if (!authService.IsAuthenticated())
            {
                if (isApiCall)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }
                context.Response.Redirect("/Auth/Login");
                return;
            }

            // For API calls, require authentication but allow controller to handle authorization
            if (isApiCall)
            {
                await _next(context);
                return;
            }

            // For page requests, check permissions here
            var hasPermission = await CheckPagePermissions(context);
            if (!hasPermission)
            {
                context.Response.Redirect("/Auth/Unauthorized");
                return;
            }

            await _next(context);
        }

        private async Task<bool> CheckPagePermissions(HttpContext context)
        {
            try
            {
                // Extract controller and action from route values OR path
                var controller = context.Request.RouteValues["controller"]?.ToString();
                var action = context.Request.RouteValues["action"]?.ToString();

                // FALLBACK: If route values are empty, try to parse from path
                if (string.IsNullOrEmpty(controller) || string.IsNullOrEmpty(action))
                {
                    var pathSegments = ExtractControllerActionFromPath(context.Request.Path.Value);
                    controller = pathSegments.Controller;
                    action = pathSegments.Action;
                }

                if (string.IsNullOrEmpty(controller) || string.IsNullOrEmpty(action))
                {
                    return true;
                }

                // Skip permission check for certain controllers
                var skipPermissionCheck = new[] { "Home", "Auth", "Session", "Error" };
                if (skipPermissionCheck.Contains(controller, StringComparer.OrdinalIgnoreCase))
                {
                    return true;
                }

                // Get user information from session
                var userIdStr = context.Session.GetString("UserID");
                var userTypeIdStr = context.Session.GetString("UserRole");

                if (!int.TryParse(userTypeIdStr, out var userTypeId))
                {
                    return false;
                }

                int? userId = null;
                if (int.TryParse(userIdStr, out var parsedUserId))
                {
                    userId = parsedUserId;
                }

                // Super Admin (1) has access to everything
                if (userTypeId == 1)
                {
                    return true;
                }

                // GET PAGE PERMISSIONS FROM API
                using var scope = _serviceProvider.CreateScope();
                var pageService = scope.ServiceProvider.GetService<PageService>();
                var permissionService = scope.ServiceProvider.GetService<IPermissionService>();

                if (pageService == null || permissionService == null)
                {
                    return false;
                }

                // Get page ID from database
                var pageId = await GetPageIdFromControllerAction(pageService, controller, action);
                if (pageId == 0)
                {
                    return false;
                }

                // Check permission via API - Use "access" to check PageId record existence only
                var hasPermission = await permissionService.HasPermissionAsync(userId, userTypeId, pageId, "access");

                return hasPermission;
            }
            catch (Exception)
            {
                // Log error and deny access for security
                return false;
            }
        }

        private (string Controller, string Action) ExtractControllerActionFromPath(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return (null, null);

                // Remove leading slash and split by '/'
                var segments = path.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (segments.Length == 0) return ("Home", "Index"); // Default route
                if (segments.Length == 1) return (segments[0], "Index"); // Controller only

                return (segments[0], segments[1]); // Controller and Action
            }
            catch (Exception)
            {
                return (null, null);
            }
        }

        private async Task<int> GetPageIdFromControllerAction(PageService pageService, string controller, string action)
        {
            try
            {
                // Get all pages and find matching controller/action
                var allPages = await pageService.GetAllPagesAsync();
                var page = allPages?.FirstOrDefault(p =>
                    string.Equals(p.Controller, controller, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(p.Action, action, StringComparison.OrdinalIgnoreCase));

                return page?.Id ?? 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
