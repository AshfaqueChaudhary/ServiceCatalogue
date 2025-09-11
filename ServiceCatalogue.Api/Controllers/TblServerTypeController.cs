using ServiceCatalogue.Business.Dtos.ServerTypeDto;
using ServiceCatalogue.Business.Services.ServerTypeServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class TblServerTypeController : ControllerBase
    {
        private readonly ITblServerTypeService _service;
        public TblServerTypeController(ITblServerTypeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TblServerTypeCreateDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromBody] TblServerTypeUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _service.UpdateAsync(dto);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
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

            // If the server type does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The server type does not exist." });
            }

            // If the server type is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("tblServers", "Servers")
                    .Replace("Cannot delete the server type because it is referenced in the", "Cannot delete the server type because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            return StatusCode(500, new { Error = "An error occurred while deleting the server type: " + result.Message });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetByIdAsync(id));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            return Ok(await _service.GetCountsAsync());
        }

        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> GetByNameOrKeyword(string keyword)
        {
            return Ok(await _service.GetByNameOrKeywordAsync(keyword));
        }
    }
}
