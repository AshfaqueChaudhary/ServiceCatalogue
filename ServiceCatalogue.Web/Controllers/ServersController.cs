using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Web.Models.Dtos.ServerDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace ServiceCatalogue.Web.Controllers
{
    public class ServersController : Controller
    {
        private readonly ServersService _serversService;
        private readonly IPermissionService _permissionService;
        private readonly PageService _pageService;

        public ServersController(ServersService serversService, IPermissionService permissionService, PageService pageService)
        {
            _serversService = serversService;
            _permissionService = permissionService;
            _pageService = pageService;
        }
        //public IActionResult Index()
        //{
        //    //return View();
        //    var model = new VMServers
        //    {
        //        // Initialize properties as needed
        //    };
        //    return View(model);
        //}

        public async Task<IActionResult> Index()
        {
            // Resolve page permissions server-side to avoid UI flicker
            await SetServerPagePermissionsAsync();

            var viewModel = new VMServers
            {
                OSOptions = (await _serversService.GetOSOptionsAsync())
                    .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.ServerOsname }),

                OSVersionOptions = (await _serversService.GetOSVersionOptionsAsync())
                    .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.ServerOsverName }),

                EnvOptions = (await _serversService.GetEnvOptionsAsync())
                    .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.ServerEnvName }),

                ServerTypeOptions = (await _serversService.GetServerTypeOptionsAsync())
                    .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.ServerTypeName }),

                OwnerOptions = (await _serversService.GetOwnerOptionsAsync())
                    .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.ServerOwnerName }),



                ServerZoneOptions = (await _serversService.GetZoneOptionsAsync())
                    .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.ZoneName }),

                IsActive = true  // default value
            };

            return View(viewModel);
        }

        private async Task SetServerPagePermissionsAsync()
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

                // Find pageId for Servers
                var pages = await _pageService.GetAllPagesAsync();
                var serversPage = pages?.FirstOrDefault(p => string.Equals(p.Controller, "Servers", StringComparison.OrdinalIgnoreCase) && string.Equals(p.Action, "Index", StringComparison.OrdinalIgnoreCase));
                var pageId = serversPage?.Id ?? 0;

                bool canView = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "view");
                bool canCreate = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "create");
                bool canEdit = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "edit");
                bool canDelete = pageId > 0 && await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, "delete");

                ViewBag.PagePermissions = new { CanView = canView, CanCreate = canCreate, CanEdit = canEdit, CanDelete = canDelete };
            }
            catch
            {
                // On any error, default to no permissions
                ViewBag.PagePermissions = new { CanView = false, CanCreate = false, CanEdit = false, CanDelete = false };
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServers()
        {
            var servers = await _serversService.GetAllServersAsync();
            return Json(servers);
        }

        [HttpGet]
        public async Task<IActionResult> GetServersCount()
        {
            var counts = await _serversService.GetServersCountAsync();
            return Json(counts);
        }

        [HttpGet]
        public async Task<IActionResult> GetServerById(int id)
        {
            try
            {
                var server = await _serversService.GetServerByIdAsync(id);
                return Json(server);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertServer([FromBody] VServerCreateDto server)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdServer = await _serversService.InsertServerAsync(server);
                return CreatedAtAction(nameof(GetServerById), new { id = createdServer.Id }, createdServer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateServer([FromBody] VServerUpdateDto server)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _serversService.UpdateServerAsync(server);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteServer(int id)
        {
            try
            {
                var apiResponse = await _serversService.DeleteServerAsync(id);

                // قراءة الـ content من الـ API response
                var content = await apiResponse.Content.ReadAsStringAsync();

                // إرجاع نفس الـ status code و الـ content من الـ API
                return StatusCode((int)apiResponse.StatusCode, string.IsNullOrEmpty(content) ? null : JsonSerializer.Deserialize<object>(content));
            }
            catch (Exception ex)
            {
                // لو حصل خطأ غير متوقع (مثلاً مشكلة شبكة)
                return StatusCode(500, new { error = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchServers(
        string serverName = null,
        int? serverOSId = null,
        int? serverOSVerId = null,
        int? serverEnvId = null,
        int? serverTypeId = null,
        int? serverOwnerId = null,
        int? serverZoneId = null,
        string serverIP = null,
        bool? isActive = null,
        string description = null,
        string osName = null,
        string ownerName = null,
        string envName = null,
        string typeName = null)
        {
            try
            {
                var result = await _serversService.SearchServersAsync(
                    serverName,
                    serverOSId,
                    serverOSVerId,
                    serverEnvId,
                    serverTypeId,
                    serverOwnerId,
                    serverZoneId,
                    serverIP,
                    isActive,
                    description,
                    osName,
                    ownerName,
                    envName,
                    typeName);

                var resultList = result?.ToList() ?? new List<VServerViewDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} server(s) matching your search criteria"
                        : "No servers found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<VServerViewDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching servers. Please try again later.",
                    data = new List<VServerViewDto>(),
                    error = ex.Message
                });
            }
        }

        //lookup options 
        // GET: Servers/Create
        //public async Task<IActionResult> Create()
        //{
        //    var viewModel = new VMServers
        //    {
        //        OSOptions = (await _serversService.GetOSOptionsAsync())
        //            .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Name }),
        //        OSVersionOptions = (await _serversService.GetOSVersionOptionsAsync())
        //            .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Name }),
        //        EnvOptions = (await _serversService.GetEnvOptionsAsync())
        //            .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name }),
        //        ServerTypeOptions = (await _serversService.GetServerTypeOptionsAsync())
        //            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }),
        //        OwnerOptions = (await _serversService.GetOwnerOptionsAsync())
        //            .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Name }),
        //        IsActive = true  // default value
        //    };

        //    return View(viewModel);
        //}

        // POST: Servers/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(VMServers viewModel)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var serverDto = new VServerCreateDto
        //        {
        //            ServerName = viewModel.ServerName,
        //            ServerIP = viewModel.ServerIP,
        //            ServerOSId = viewModel.SelectedOSId,
        //            ServerOSVerId = viewModel.SelectedOSVersionId,
        //            ServerEnvId = viewModel.SelectedEnvId,
        //            ServerTypeId = viewModel.SelectedServerTypeId,
        //            ServerOwnerId = viewModel.SelectedOwnerId,
        //            IsActive = viewModel.IsActive,
        //            Description = viewModel.Description
        //        };

        //        await _serversService.InsertServerAsync(serverDto);
        //        return RedirectToAction(nameof(Index));
        //    }

        //    // Repopulate lookup options on validation failure.
        //    viewModel.OSOptions = (await _serversService.GetOSOptionsAsync())
        //        .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Name });
        //    viewModel.OSVersionOptions = (await _serversService.GetOSVersionOptionsAsync())
        //        .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Name });
        //    viewModel.EnvOptions = (await _serversService.GetEnvOptionsAsync())
        //        .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name });
        //    viewModel.ServerTypeOptions = (await _serversService.GetServerTypeOptionsAsync())
        //        .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
        //    viewModel.OwnerOptions = (await _serversService.GetOwnerOptionsAsync())
        //        .Select(o => new SelectListItem { Value = o.Id.ToString(), Text = o.Name });

        //    return View(viewModel);
        //}
    }
}
