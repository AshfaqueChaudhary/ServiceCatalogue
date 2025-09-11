using ServiceCatalogue.Business.Dtos.ServerZoneDtos;
using ServiceCatalogue.Business.Services.ServerZoneServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ServerZoneController : ControllerBase
    {
        private readonly IServerZoneService _service;

        public ServerZoneController(IServerZoneService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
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
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> GetByNameOrKeyword(string keyword)
        {
            try
            {
                var result = await _service.GetByNameOrKeywordAsync(keyword);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            try
            {
                var count = await _service.GetCountsAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServerZoneDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                await _service.CreateAsync(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateServerZoneDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _service.UpdateAsync(dto);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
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

            // If the server zone does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The server zone does not exist." });
            }

            // If the server zone is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("tblServers", "Servers")
                    .Replace("Cannot delete the server zone because it is referenced in the", "Cannot delete the server zone because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            return StatusCode(500, new { Error = "An error occurred while deleting the server zone: " + result.Message });
        }
    }
}