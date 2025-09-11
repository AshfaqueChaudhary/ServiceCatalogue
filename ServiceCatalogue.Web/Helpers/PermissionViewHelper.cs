using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using ServiceCatalogue.Web.Services;

namespace ServiceCatalogue.Web.Helpers
{
    public static class PermissionViewHelper
    {
        /// <summary>
        /// Renders a permission-aware button that shows Edit or View based on user permissions
        /// </summary>
        public static IHtmlContent PermissionButton(this IHtmlHelper htmlHelper, string text, string action, object? routeValues = null, object? htmlAttributes = null, string permission = "edit")
        {
            var context = htmlHelper.ViewContext.HttpContext;
            var userTypeIdStr = context.Session.GetString("UserRole");
            var userIdStr = context.Session.GetString("UserId");
            
            // Get permission service from DI
            var permissionService = context.RequestServices.GetService<IPermissionService>();
            
            var hasPermission = CheckUserPermission(permissionService, permission, userTypeIdStr, userIdStr, htmlHelper);

            if (!hasPermission && permission != "view")
            {
                // If no permission for the requested action, don't render button at all
                return HtmlString.Empty;
            }

            // Determine button properties based on permission - NO FLICKERING!
            var isEditPermission = hasPermission && permission == "edit";
            var buttonText = isEditPermission ? text : text.Replace("Edit", "View").Replace("Update", "View");
            var buttonClass = isEditPermission ? "btn btn-sm btn-primary editBtn" : "btn btn-sm btn-info btn-view";
            var iconClass = isEditPermission ? "fa fa-edit" : "fa fa-eye";

            var attributes = new Dictionary<string, object>
            {
                ["class"] = buttonClass,
                ["data-permission"] = permission,
                ["data-has-permission"] = hasPermission.ToString().ToLower(),
                ["data-rendered-server-side"] = "true" // Mark as server-rendered to skip JS processing
            };

            // Merge additional HTML attributes
            if (htmlAttributes != null)
            {
                foreach (var prop in htmlAttributes.GetType().GetProperties())
                {
                    var value = prop.GetValue(htmlAttributes);
                    if (value != null)
                    {
                        attributes[prop.Name.Replace('_', '-')] = value;
                    }
                }
            }

            // Build URL
            var controller = htmlHelper.ViewContext.RouteData.Values["controller"]?.ToString();
            var urlHelper = $"/{controller}/{action}";
            
            if (routeValues != null)
            {
                var queryParams = new List<string>();
                foreach (var prop in routeValues.GetType().GetProperties())
                {
                    var value = prop.GetValue(routeValues);
                    if (value != null)
                    {
                        queryParams.Add($"{prop.Name}={value}");
                    }
                }
                if (queryParams.Count > 0)
                {
                    urlHelper += "?" + string.Join("&", queryParams);
                }
            }

            // Generate attributes string
            var attributesStr = string.Join(" ", attributes.Select(a => $"{a.Key}=\"{a.Value}\""));

            return new HtmlString($@"<a href=""{urlHelper}"" {attributesStr}>
                <i class=""{iconClass}""></i> {buttonText}
            </a>");
        }

        /// <summary>
        /// Renders a permission-aware Add/Create button
        /// </summary>
        public static IHtmlContent PermissionAddButton(this IHtmlHelper htmlHelper, string text = "Add New", string action = "Create", object? routeValues = null, object? htmlAttributes = null)
        {
            var context = htmlHelper.ViewContext.HttpContext;
            var userTypeIdStr = context.Session.GetString("UserRole");
            var userIdStr = context.Session.GetString("UserId");
            var permissionService = context.RequestServices.GetService<IPermissionService>();
            
            var hasPermission = CheckUserPermission(permissionService, "create", userTypeIdStr, userIdStr, htmlHelper);

            if (!hasPermission)
            {
                return HtmlString.Empty; // Don't render if no create permission
            }

            var attributes = new Dictionary<string, object>
            {
                ["class"] = "btn btn-primary btn-add",
                ["data-permission"] = "create",
                ["data-has-permission"] = "true",
                ["data-rendered-server-side"] = "true"
            };

            // Merge additional HTML attributes
            if (htmlAttributes != null)
            {
                foreach (var prop in htmlAttributes.GetType().GetProperties())
                {
                    var value = prop.GetValue(htmlAttributes);
                    if (value != null)
                    {
                        attributes[prop.Name.Replace('_', '-')] = value;
                    }
                }
            }

            var controller = htmlHelper.ViewContext.RouteData.Values["controller"]?.ToString();
            var urlHelper = $"/{controller}/{action}";
            
            if (routeValues != null)
            {
                var queryParams = new List<string>();
                foreach (var prop in routeValues.GetType().GetProperties())
                {
                    var value = prop.GetValue(routeValues);
                    if (value != null)
                    {
                        queryParams.Add($"{prop.Name}={value}");
                    }
                }
                if (queryParams.Count > 0)
                {
                    urlHelper += "?" + string.Join("&", queryParams);
                }
            }

            var attributesStr = string.Join(" ", attributes.Select(a => $"{a.Key}=\"{a.Value}\""));

            return new HtmlString($@"<a href=""{urlHelper}"" {attributesStr}>
                <i class=""fa fa-plus""></i> {text}
            </a>");
        }

        /// <summary>
        /// Renders a permission-aware Delete button
        /// </summary>
        public static IHtmlContent PermissionDeleteButton(this IHtmlHelper htmlHelper, string text = "Delete", string onclick = "", object? htmlAttributes = null)
        {
            var context = htmlHelper.ViewContext.HttpContext;
            var userTypeIdStr = context.Session.GetString("UserRole");
            var userIdStr = context.Session.GetString("UserId");
            var permissionService = context.RequestServices.GetService<IPermissionService>();
            
            var hasPermission = CheckUserPermission(permissionService, "delete", userTypeIdStr, userIdStr, htmlHelper);

            if (!hasPermission)
            {
                return HtmlString.Empty; // Don't render if no delete permission
            }

            var attributes = new Dictionary<string, object>
            {
                ["class"] = "btn btn-sm btn-danger deleteBtn",
                ["data-permission"] = "delete",
                ["data-has-permission"] = "true",
                ["data-rendered-server-side"] = "true",
                ["onclick"] = onclick
            };

            // Merge additional HTML attributes
            if (htmlAttributes != null)
            {
                foreach (var prop in htmlAttributes.GetType().GetProperties())
                {
                    var value = prop.GetValue(htmlAttributes);
                    if (value != null)
                    {
                        attributes[prop.Name.Replace('_', '-')] = value;
                    }
                }
            }

            var attributesStr = string.Join(" ", attributes.Select(a => $"{a.Key}=\"{a.Value}\""));

            return new HtmlString($@"<button type=""button"" {attributesStr}>
                <i class=""fa fa-trash""></i> {text}
            </button>");
        }

        private static bool CheckUserPermission(IPermissionService? permissionService, string permission, string? userTypeIdStr, string? userIdStr, IHtmlHelper htmlHelper)
        {
            if (!int.TryParse(userTypeIdStr, out var userTypeId))
            {
                return false;
            }

            // Super Admin and Admin have all permissions
            if (userTypeId == 1 || userTypeId == 2)
            {
                return true;
            }

            // For other users, check specific permissions via the database
            if (permissionService != null && int.TryParse(userIdStr, out var userId))
            {
                try
                {
                    // Get current page ID
                    var controller = htmlHelper.ViewContext.RouteData.Values["controller"]?.ToString();
                    var pageId = GetPageIdFromController(controller);
                    
                    if (pageId > 0)
                    {
                        // Use the actual permission service to check database
                        var hasPermissionTask = permissionService.HasPermissionAsync(userId, userTypeId, pageId, permission);
                        return hasPermissionTask.GetAwaiter().GetResult();
                    }
                }
                catch
                {
                    // Fall through to default logic
                }
            }

            return false;
        }

        private static int GetPageIdFromController(string? controller)
        {
            return controller?.ToLower() switch
            {
                "home" => 26,
                "servers" => 27,
                "applications" => 28,
                "database" => 29,
                "domains" => 30,
                "accounts" => 31,
                "configurations" => 32,
                "emailsettings" => 33,
                "users" => 34,
                "usertypes" => 35,
                "pages" => 36,
                _ => 0
            };
        }
    }
}