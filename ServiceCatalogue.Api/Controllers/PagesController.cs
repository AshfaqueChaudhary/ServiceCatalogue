using ServiceCatalogue.Business.Dtos.PageDtos;
using ServiceCatalogue.Business.Services.PageServices;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PagesController : ControllerBase
    {
        private readonly IPageService _pageService;

        public PagesController(IPageService pageService)
        {
            _pageService = pageService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PageReadDto>>> GetAll()
        {
            try
            {
                var pages = await _pageService.GetAllPagesAsync();
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve pages", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PageReadDto>> GetById(int id)
        {
            try
            {
                var page = await _pageService.GetPageByIdAsync(id);
                if (page == null)
                    return NotFound(new { message = "Page not found" });

                return Ok(page);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve page", error = ex.Message });
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            try
            {
                var count = await _pageService.GetPagesCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get pages count", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<PageReadDto>> Create(PageCreateDto pageDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdPage = await _pageService.CreatePageAsync(pageDto);
                return CreatedAtAction(nameof(GetById), new { id = createdPage.Id }, createdPage);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create page", error = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(PageUpdateDto pageDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _pageService.UpdatePageAsync(pageDto);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (ArgumentException)
            {
                return NotFound(new { message = "Page not found" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update page", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _pageService.DeletePageAsync(id);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete page", error = ex.Message });
            }
        }

        [HttpGet("dropdown")]
        public async Task<ActionResult> GetForDropdown()
        {
            try
            {
                var pages = await _pageService.GetPagesForDropdownAsync();
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get pages for dropdown", error = ex.Message });
            }
        }

        [HttpGet("main-menu")]
        public async Task<ActionResult> GetMainMenuPages()
        {
            try
            {
                var pages = await _pageService.GetMainMenuPagesAsync();
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get main menu pages", error = ex.Message });
            }
        }

        [HttpGet("settings-menu")]
        public async Task<ActionResult> GetSettingsMenuPages()
        {
            try
            {
                var pages = await _pageService.GetSettingsMenuPagesAsync();
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get settings menu pages", error = ex.Message });
            }
        }

        [HttpGet("{pageId}/permissions")]
        public async Task<ActionResult> GetPagePermissions(int pageId)
        {
            try
            {
                var permissions = await _pageService.GetPagePermissionsAsync(pageId);

                // Filter out Super Admin permissions from the response since they shouldn't be managed
                var configurablePermissions = permissions.Where(p => p.UserTypeId != 1).ToList();

                return Ok(configurablePermissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get page permissions", error = ex.Message });
            }
        }

        [HttpPost("{pageId}/permissions")]
        public async Task<ActionResult> SetPagePermissions(int pageId, [FromBody] List<UserTypePermissionDto> permissions)
        {
            try
            {
                // Filter out any Super Admin permissions that might have been sent
                var configurablePermissions = permissions.Where(p => p.UserTypeId != 1).ToList();

                var result = await _pageService.SavePagePermissionsAsync(pageId, configurablePermissions);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to set page permissions", error = ex.Message });
            }
        }

        [HttpGet("by-controller/{controller}")]
        public async Task<ActionResult> GetPagesByController(string controller)
        {
            try
            {
                var pages = await _pageService.GetPagesByControllerAsync(controller);
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get pages by controller", error = ex.Message });
            }
        }

        [HttpGet("{pageId}/children")]
        public async Task<ActionResult> GetChildPages(int pageId)
        {
            try
            {
                var childPages = await _pageService.GetChildPagesAsync(pageId);
                return Ok(childPages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get child pages", error = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult> SearchPages(
    [FromQuery] string? pageName = null,
    [FromQuery] string? pageController = null,
    [FromQuery] string? pageAction = null,
    [FromQuery] string? parentPage = null,
    [FromQuery] bool? isMainMenu = null,
    [FromQuery] bool? isActive = null,
    [FromQuery] string? description = null,
    [FromQuery] int? parentPageId = null,
    [FromQuery] string? iconClass = null)
        {
            try
            {
                var searchCriteria = new PageSearchCriteriaDto
                {
                    PageName = pageName,
                    PageController = pageController,
                    PageAction = pageAction,
                    ParentPage = parentPage,
                    IsMainMenu = isMainMenu,
                    IsActive = isActive,
                    Description = description,
                    ParentPageId = parentPageId,
                    IconClass = iconClass
                };

                var pages = await _pageService.SearchPagesAsync(searchCriteria);
                return Ok(pages);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to search pages", error = ex.Message });
            }
        }
    }
}