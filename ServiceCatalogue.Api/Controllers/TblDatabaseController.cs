using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Business.Services.DataBaseServices;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class TblDatabaseController : ControllerBase
    {
        private readonly ITblDatabaseService _service;

        public TblDatabaseController(ITblDatabaseService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TblDatabaseCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _service.CreateAsync(dto);
                return Ok(dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while creating the database.", error = ex.Message });
            }
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] TblDatabaseUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _service.UpdateAsync(dto);
                return Ok(dto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while updating the database.", error = ex.Message });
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

            // If the database does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The database does not exist." });
            }

            // If the database is referenced by a server
            if (result.Message.Contains("referenced by"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("TblServer", "Servers")
                    .Replace("Cannot delete the database because it is referenced by", "Cannot delete the database because it is referenced by");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            return StatusCode(500, new { Error = "An error occurred while deleting the database: " + result.Message });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                {
                    return NotFound(new { message = $"Database with ID {id} not found." });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while retrieving the database.", error = ex.Message });
            }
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
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while retrieving databases.", error = ex.Message });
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
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while counting databases.", error = ex.Message });
            }
        }
        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> Search(string keyword)
        {
            try
            {
                var result = await _service.GetByNameOrKeywordAsync(keyword);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { message = "An error occurred while searching databases.", error = ex.Message });
            }
        }


        // Endpoint البحث الجديد
        [HttpGet("search")]
        public async Task<IActionResult> SearchDatabases(
            [FromQuery] string dbName = null,
            [FromQuery] string dbDesc = null,
            [FromQuery] int? dbTypeId = null,
            [FromQuery] int? serverId = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] bool? dbNeedToMoveToRac = null,
            [FromQuery] bool? dbMovedToRac = null)
        {
            try
            {
                var criteria = new TblDatabaseSearchCriteriaDto
                {
                    DbName = dbName,
                    DbDesc = dbDesc,
                    DbTypeId = dbTypeId,
                    ServerId = serverId,
                    IsActive = isActive,
                    DbNeedToMoveToRac = dbNeedToMoveToRac,
                    DbMovedToRac = dbMovedToRac
                };

                var result = await _service.SearchAsync(criteria);
                var resultList = result?.ToList() ?? new List<TblDatabaseReadDto>();
                return Ok(new
                {
                    isSuccess = true,
                    data = result,
                    message = $"Found {resultList.Count} database(s) matching your search criteria",
                    statusCode = 200
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isSuccess = false,
                    data = new List<VServerViewDto>(),
                    message = ex.Message,
                    statusCode = 500
                });
            }
        }


        [HttpGet("database-servers")]
        public async Task<IActionResult> GetDatabaseServers()
        {
            try
            {
                var result = await _service.GetDatabaseServersAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                return StatusCode(500, new { message = "حدث خطأ أثناء استرجاع السيرفرات من نوع داتابيز.", error = ex.Message });
            }
        }
    }
}


