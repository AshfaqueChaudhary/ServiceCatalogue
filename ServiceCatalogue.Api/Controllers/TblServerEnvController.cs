using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;
using ServiceCatalogue.Business.Services.ServerEnvServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class TblServerEnvController : ControllerBase
    {
        private readonly ITblServerEnvService _service;
        private readonly ILogger<TblServerEnvController> _logger;
        public TblServerEnvController(ITblServerEnvService service, ILogger<TblServerEnvController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [HttpPost]
        public async Task<IActionResult> Add(TblServerEnvCreateDto dto) => Ok(await _service.AddAsync(dto));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
        [HttpGet("count")]
        public async Task<IActionResult> GetCount() => Ok(await _service.GetCountsAsync());
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] TblServerEnvUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Update TblServerEnv failed due to invalid model state for ID {Id}.", dto.Id);
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.UpdateAsync(dto);
                if (!result)
                {
                    _logger.LogWarning("TblServerEnv with ID {Id} not found.", dto.Id);
                    return NotFound(new { success = false, message = $"Server Environment with ID {dto.Id} not found." });
                }
                return Ok(new { success = true, message = "Server Environment updated successfully." });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Validation error during TblServerEnv update for ID {Id}: {ErrorMessage}", dto.Id, ex.Message);
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during TblServerEnv update for ID {Id}.", dto.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { Error = "The ID is invalid." });

            var result = await _service.DeleteAsync(id);

            if (result.IsSuccess)
            {
                return NoContent(); // 204 No Content for successful deletion
            }

            // If the server environment does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The server environment does not exist." });
            }

            // If the server environment is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("tblServers", "Servers")
                    .Replace("Cannot delete the server environment because it is referenced in the", "Cannot delete the server environment because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            return StatusCode(500, new { Error = "An error occurred while deleting the server environment: " + result.Message });
        }
        [HttpGet("ByName/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var result = await _service.GetByNameAsync(name);
            return result != null ? Ok(result) : NotFound();
        }
    }
}
