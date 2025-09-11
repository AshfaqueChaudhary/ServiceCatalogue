using ServiceCatalogue.Business.Dtos.ApiEndpointDtos;
using ServiceCatalogue.Web.Models.Dtos.ApiEndpoint;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class ApiEndpointsController : Controller
    {
        private readonly ApiEndpointsService _apiEndpointsService;

        public ApiEndpointsController(ApiEndpointsService apiEndpointsService)
        {
            _apiEndpointsService = apiEndpointsService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Get API applications (tblApplicationType = 2 for 'Service - API')
                var apiApplications = await _apiEndpointsService.GetApiApplicationsAsync();

                var viewModel = new ApiEndpointVM
                {
                    ApplicationOptions = apiApplications.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.AppName
                    })
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllApiEndpoints()
        {
            try
            {
                var apiEndpoints = await _apiEndpointsService.GetAllApiEndpointsAsync();
                //return Json(new { success = true, data = apiEndpoints });
                return Json(apiEndpoints);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllApiEndpoints: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetApiEndpointsCount()
        {
            try
            {
                var count = await _apiEndpointsService.GetApiEndpointsCountAsync();
                return Json(count);
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetApiEndpointById(int id)
        {
            try
            {
                var apiEndpoint = await _apiEndpointsService.GetApiEndpointByIdAsync(id);
                return Json(apiEndpoint);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetApiEndpointsByApplication(int applicationId)
        {
            try
            {
                var apiEndpoints = await _apiEndpointsService.GetApiEndpointsByApplicationAsync(applicationId);
                return Json(new { success = true, data = apiEndpoints });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetApiEndpointsByApplication: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateApiEndpoint([FromBody] ApiEndpointCreateDto apiEndpointData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(userName) || !int.TryParse(userName, out int userId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                apiEndpointData.CreatedBy = userId;
                var createdApiEndpoint = await _apiEndpointsService.CreateApiEndpointAsync(apiEndpointData);
                return Ok(createdApiEndpoint);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateApiEndpoint([FromBody] ApiEndpointUpdateDto apiEndpointData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (!string.IsNullOrEmpty(userName) && int.TryParse(userName, out int userId))
                {
                    apiEndpointData.LastUpdatedBy = userId;
                }

                await _apiEndpointsService.UpdateApiEndpointAsync(apiEndpointData);
                return Ok(apiEndpointData);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteApiEndpoint(int id)
        {
            try
            {
                await _apiEndpointsService.DeleteApiEndpointAsync(id);
                return Ok(new { Message = "API Endpoint deleted successfully" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchApiEndpoints(
            string? endpointName = null,
            string? endpointPath = null,
            string? httpMethod = null,
            string? controllerName = null,
            string? actionName = null,
            string? description = null,
            int? applicationId = null,
            bool? isActive = null)
        {
            try
            {
                var result = await _apiEndpointsService.SearchApiEndpointsAsync(
                    endpointName, endpointPath, httpMethod, controllerName,
                    actionName, description, applicationId, isActive);

                var resultList = result?.ToList() ?? new List<ApiEndpointReadDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} API endpoint(s) matching your search criteria"
                        : "No API endpoints found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<ApiEndpointReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching API endpoints. Please try again later.",
                    data = new List<ApiEndpointReadDto>(),
                    error = ex.Message
                });
            }
        }
    }
}