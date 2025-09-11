using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
using ServiceCatalogue.Business.Services.ApplicationTypeServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApplicationTypeController : ControllerBase
    {

        private readonly IApplicationTypeService _service;
        private readonly ILogger<ApplicationTypeController> _logger;
        public ApplicationTypeController(IApplicationTypeService service, ILogger<ApplicationTypeController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApplicationTypeCreateDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok(dto);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ApplicationTypeUpdateDto dto)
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

            // If the application type does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The application type does not exist." });
            }

            // If the application type is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("tblApplications", "Applications")
                    .Replace("Cannot delete the application type because it is referenced in the", "Cannot delete the application type because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            _logger.LogError("An error occurred while deleting the application type with ID {Id}: {Message}", id, result.Message);
            return StatusCode(500, new { Error = "An error occurred while deleting the application type: " + result.Message });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result != null ? Ok(result) : NotFound(new { message = "العنصر غير موجود" });
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> GetByNameOrKeyword(string keyword)
        {
            return Ok(await _service.GetByNameOrKeywordAsync(keyword));
        }
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _service.GetCountsAsync();
            return Ok(count);
        }
    }
}
