using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Services.ApplicationServices;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _service;
        private readonly ILogger<ApplicationController> _logger;

        public ApplicationController(IApplicationService service, ILogger<ApplicationController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApplicationCreateDto dto)
        {
            await _service.AddAsync(dto);
            return Ok(dto);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ApplicationUpdateDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok(dto);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { Error = "The ID is invalid." });

            var result = await _service.DeleteAsync(id);

            if (result.IsSuccess)
            {
                return NoContent(); // 204 No Content for successful deletion
            }

            // If the application does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The application does not exist." });
            }

            // If the application is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("ConfigurationSettings", "Configuration Settings")
                    .Replace("tblDomains", "Domains")
                    .Replace("tblAccount", "Account")
                    .Replace("Cannot delete the application because it is referenced in the", "Cannot delete the application because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            _logger.LogError("An error occurred while deleting the application with ID {Id}: {Message}", id, result.Message);
            return StatusCode(500, new { Error = "An error occurred while deleting the application: " + result.Message });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));
        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetByName(string name) => Ok(await _service.GetByNameAsync(name));
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("count")]
        public async Task<IActionResult> GetCount() => Ok(await _service.GetApplicationsCounstAsync());
        // Endpoint البحث الجديد
        [HttpGet("search")]
        public async Task<IActionResult> SearchApplications(
            [FromQuery] string appName = null,
            [FromQuery] string appUrl = null,
            [FromQuery] int? appPort = null,
            [FromQuery] string appPool = null,
            [FromQuery] string appDesc = null,
            [FromQuery] int? appType = null,
            [FromQuery] bool? isServiceOnline = null,
            [FromQuery] int? serverId = null,
            [FromQuery] string appPhysicalPath = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var criteria = new ApplicationSearchCriteriaDto
                {
                    AppName = appName,
                    AppUrl = appUrl,
                    AppPort = appPort,
                    AppPool = appPool,
                    AppDesc = appDesc,
                    AppType = appType,
                    IsServiceOnline = isServiceOnline,
                    ServerId = serverId,
                    AppPhysicalPath = appPhysicalPath,
                    IsActive = isActive
                };

                var result = await _service.SearchAsync(criteria);
                var resultList = result.ToList();

                return Ok(new
                {
                    isSuccess = true,
                    data = result,
                    message = $"Found {resultList.Count} application(s) matching your search criteria",
                    statusCode = 200
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    //success = false,
                    //message = "An error occurred while searching applications.",
                    //error = ex.Message


                    isSuccess = false,
                    data = new List<ApplicationReadDto>(),
                    message = "An error occurred while application servers. Please try again later.",
                    statusCode = 500
                });
            }
        }
    }
}
