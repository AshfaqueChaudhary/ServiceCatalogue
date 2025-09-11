using ServiceCatalogue.Business.Dtos.ApiEndpointDtos;
using ServiceCatalogue.Business.Services.ApiEndpointServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApiEndpointController : ControllerBase
    {
        private readonly IApiEndpointService _service;
        private readonly ILogger<ApiEndpointController> _logger;

        public ApiEndpointController(IApiEndpointService service, ILogger<ApiEndpointController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all API endpoints");
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                return result != null ? Ok(result) : NotFound(new { message = "API Endpoint not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API endpoint with ID {Id}", id);
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }

        [HttpGet("application/{applicationId}")]
        public async Task<IActionResult> GetByApplicationId(int applicationId)
        {
            try
            {
                var result = await _service.GetByApplicationIdAsync(applicationId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API endpoints for application {ApplicationId}", applicationId);
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? endpointName,
            [FromQuery] string? endpointPath,
            [FromQuery] string? httpMethod,
            [FromQuery] string? controllerName,
            [FromQuery] string? actionName,
            [FromQuery] string? description,
            [FromQuery] int? applicationId,
            [FromQuery] bool? isActive)
        {
            try
            {
                var result = await _service.SearchAsync(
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
                _logger.LogError(ex, "Error searching API endpoints");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching API endpoints. Please try again later.",
                    data = new List<ApiEndpointReadDto>(),
                    error = ex.Message
                });
            }
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            try
            {
                var count = await _service.GetCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting API endpoints count");
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApiEndpointCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating API endpoint");
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ApiEndpointUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _service.UpdateAsync(dto);
                return Ok(dto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating API endpoint");
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { Error = "The ID is invalid." });

                var result = await _service.DeleteAsync(id);

                if (result.IsSuccess)
                {
                    return NoContent();
                }

                if (result.Message.Contains("does not exist"))
                {
                    return NotFound(new { Error = "The API endpoint does not exist." });
                }

                _logger.LogError("An error occurred while deleting the API endpoint with ID {Id}: {Message}", id, result.Message);
                return StatusCode(500, new { Error = "An error occurred while deleting the API endpoint: " + result.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting API endpoint with ID {Id}", id);
                return StatusCode(500, new { Error = "Internal server error" });
            }
        }
    }
}