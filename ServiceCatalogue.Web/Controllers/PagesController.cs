using ServiceCatalogue.Web.Models.Dtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class PagesController : Controller
    {
        private readonly PageService _pageService;

        public PagesController(PageService pageService)
        {
            _pageService = pageService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                return View();
            }
            catch (Exception)
            {
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPages()
        {
            var pages = await _pageService.GetAllPagesAsync();
            return Ok(pages);
        }

        [HttpGet]
        public async Task<IActionResult> GetPageCount()
        {
            // Since there's no GetPagesCountAsync, we'll get all and count
            var pages = await _pageService.GetAllPagesAsync();
            return Ok(pages.Count());
        }

        [HttpGet]
        public async Task<IActionResult> GetPageById(int id)
        {
            var page = await _pageService.GetPageByIdAsync(id);
            return Ok(page);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePage([FromBody] PageCreateDto pageData)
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

                // Map to Business DTO
                var businessDto = new ServiceCatalogue.Business.Dtos.PageDtos.PageCreateDto
                {
                    PageName = pageData.PageName,
                    Controller = pageData.Controller,
                    Action = pageData.Action,
                    Description = pageData.Description,
                    IconClass = pageData.IconClass,
                    ParentPageId = pageData.ParentPageId,
                    DisplayOrder = pageData.DisplayOrder,
                    IsActive = pageData.IsActive,
                    IsMainMenu = pageData.IsMainMenu,
                    CreatedBy = userId.ToString()
                };

                var result = await _pageService.CreatePageAsync(businessDto);
                return Ok(new { isSuccess = true, message = "Page created successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePage([FromBody] PageUpdateDto pageData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var userName = HttpContext.Session.GetString("UserName");

                // Map to Business DTO
                var businessDto = new ServiceCatalogue.Business.Dtos.PageDtos.PageUpdateDto
                {
                    Id = pageData.Id,
                    PageName = pageData.PageName,
                    Controller = pageData.Controller,
                    Action = pageData.Action,
                    Description = pageData.Description,
                    IconClass = pageData.IconClass,
                    ParentPageId = pageData.ParentPageId,
                    DisplayOrder = pageData.DisplayOrder,
                    IsActive = pageData.IsActive,
                    IsMainMenu = pageData.IsMainMenu,
                    LastUpdatedBy = !string.IsNullOrEmpty(userName) && int.TryParse(userName, out int userId) ? userId.ToString() : null
                };

                await _pageService.UpdatePageAsync(businessDto);
                return Ok(new { isSuccess = true, message = "Page updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeletePage(int id)
        {
            try
            {
                await _pageService.DeletePageAsync(id);
                return Ok(new { isSuccess = true, message = "Page deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPagesForDropdown()
        {
            try
            {
                var pages = await _pageService.GetPagesForDropdownAsync();
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> SearchPages(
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
                var result = await _pageService.SearchPagesAsync(
                    pageName, pageController, pageAction, parentPage, isMainMenu,
                    isActive, description, parentPageId, iconClass);
                //var resultList = pages?.ToList() ?? new List<PageReadDto>();

                var resultList = result?.ToList() ?? new List<ServiceCatalogue.Business.Dtos.PageDtos.PageReadDto>();


                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} pages(s) matching your search criteria"
                        : "No pages found matching your search criteria"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching pages. Please try again later.",
                    data = new List<ServiceCatalogue.Business.Dtos.PageDtos.PageReadDto>(),
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPagePermissions(int pageId)
        {
            try
            {
                var permissions = await _pageService.GetPagePermissionsAsync(pageId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get page permissions", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePagePermissions([FromBody] SavePagePermissionsRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (request.Permissions == null || !request.Permissions.Any())
                {
                    return BadRequest(new { message = "No permissions provided" });
                }

                var permissionsDto = new PagePermissionsDto
                {
                    PageId = request.PageId,
                    UserTypePermissions = request.Permissions
                };

                await _pageService.SavePagePermissionsAsync(permissionsDto);
                return Ok(new { isSuccess = true, message = "Permissions saved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = "Failed to save page permissions", error = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> IsPagesTableEmpty()
        {
            var pages = await _pageService.GetAllPagesAsync();
            return Json(!pages.Any());
        }
    }

    public class SavePagePermissionsRequest
    {
        public int PageId { get; set; }
        public List<UserTypePermissionDto> Permissions { get; set; } = new List<UserTypePermissionDto>();
    }
}