using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Web.Models.Dtos.Application;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationsService _applicationsService;
        private readonly IPermissionService _permissionService;
        private readonly PageService _pageService;

        public ApplicationsController(ApplicationsService applicationsService, IPermissionService permissionService, PageService pageService)
        {
            _applicationsService = applicationsService;
            _permissionService = permissionService;
            _pageService = pageService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                await SetApplicationsPagePermissionsAsync();

                // Get all application types
                var appTypes = await _applicationsService.GetAllAppTypesAsync();

                // Get all servers (filtered like existing code)
                var servers = (await _applicationsService.GetAllServersAsync()).Where(s => s.ServerTypeId == 1).ToList();

                // Create the view model
                var viewModel = new ApplicationVM
                {
                    ApplicationTypeOptions = appTypes.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.Name
                    }),
                    ServerOptions = servers.Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.ServerName} ({s.ServerIP})"
                    })
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        private async Task SetApplicationsPagePermissionsAsync()
        {
            try
            {
                var userTypeIdStr = HttpContext.Session.GetString("UserRole");
                var userIdStr = HttpContext.Session.GetString("UserID") ?? HttpContext.Session.GetString("UserId");

                int.TryParse(userTypeIdStr, out var userTypeId);
                int.TryParse(userIdStr, out var userId);

                // Super Admin -> all
                if (userTypeId == 1)
                {
                    ViewBag.PagePermissions = new { CanView = true, CanCreate = true, CanEdit = true, CanDelete = true };
                    return;
                }

                // Find pageId for Applications
                var pages = await _pageService.GetAllPagesAsync();
                var appsPage = pages?.FirstOrDefault(p => string.Equals(p.Controller, "Applications", StringComparison.OrdinalIgnoreCase) && string.Equals(p.Action, "Index", StringComparison.OrdinalIgnoreCase));
                var pageId = appsPage?.Id ?? 0;

                bool canView = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "view");
                bool canCreate = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "create");
                bool canEdit = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "edit");
                bool canDelete = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "delete");

                ViewBag.PagePermissions = new { CanView = canView, CanCreate = canCreate, CanEdit = canEdit, CanDelete = canDelete };
            }
            catch
            {
                ViewBag.PagePermissions = new { CanView = false, CanCreate = false, CanEdit = false, CanDelete = false };
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllApplications()
        {
            var lstApplications = await _applicationsService.GetAllApplicationsAsync();
            return Json(lstApplications);
        }

        [HttpGet]
        public async Task<IActionResult> GetApplicationsCount()
        {
            var count = await _applicationsService.GetApplicationsCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetApplicationById(int id)
        {
            try
            {
                var application = await _applicationsService.GetApplicationByIdAsync(id);
                return Json(application);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplication([FromBody] ApplicationCreateDto applicationData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(userName))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }
                if (!int.TryParse(userName, out int userId))
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }
                applicationData.CreatedBy = userId;

                var createdApplication = await _applicationsService.CreateApplicationAsync(applicationData);
                return CreatedAtAction(nameof(GetApplicationById), new { id = createdApplication.Id }, createdApplication);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateApplication([FromBody] ApplicationUpdateDto applicationData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _applicationsService.UpdateApplicationAsync(applicationData);
                return Ok(applicationData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            try
            {
                await _applicationsService.DeleteApplicationAsync(id);
                return Ok(new { Message = "Application deleted successfully" });
            }
            catch (HttpRequestException ex)
            {
                switch (ex.StatusCode)
                {
                    case System.Net.HttpStatusCode.NotFound:
                        return NotFound(new { Error = "Application not found" });
                    case System.Net.HttpStatusCode.Conflict:
                        return Conflict(new { Error = ex.Message });
                    case System.Net.HttpStatusCode.Unauthorized:
                        return Unauthorized(new { Error = "You are not authorized to delete the application" });
                    default:
                        return StatusCode(500, new { Error = $"An error occurred while deleting the application: {ex.Message}" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchApplications(
            string appName = null,
            string appUrl = null,
            int? appPort = null,
            string appPool = null,
            string appDesc = null,
            int? appType = null,
            bool? isServiceOnline = null,
            int? serverId = null,
            string appPhysicalPath = null,
            bool? isActive = null)
        {
            try
            {
                var result = await _applicationsService.SearchApplicationsAsync(
                    appName, appUrl, appPort, appPool, appDesc, appType,
                    isServiceOnline, serverId, appPhysicalPath, isActive);

                var resultList = result?.ToList() ?? new List<ApplicationReadDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} application(s) matching your search criteria"
                        : "No applications found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<ApplicationReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching applications. Please try again later.",
                    data = new List<ApplicationReadDto>(),
                    error = ex.Message
                });
            }
        }
    }
}
