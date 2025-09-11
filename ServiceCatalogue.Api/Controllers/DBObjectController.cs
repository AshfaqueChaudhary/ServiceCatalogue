using ServiceCatalogue.Business.Dtos.DBObjectDtos;
using ServiceCatalogue.Business.Services.DBObjectServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DBObjectController : ControllerBase
    {
        private readonly IDBObjectService _dbObjectService;

        public DBObjectController(IDBObjectService dbObjectService)
        {
            _dbObjectService = dbObjectService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DBObjectReadDto>>> GetAll()
        {
            var dbObjects = await _dbObjectService.GetAllAsync();
            return Ok(dbObjects);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DBObjectReadDto>> GetById(int id)
        {
            var dbObject = await _dbObjectService.GetByIdAsync(id);
            if (dbObject == null)
                return NotFound();

            return Ok(dbObject);
        }

        [HttpGet("application/{applicationId}")]
        public async Task<ActionResult<IEnumerable<DBObjectReadDto>>> GetByApplicationId(int applicationId)
        {
            var dbObjects = await _dbObjectService.GetByApplicationIdAsync(applicationId);
            return Ok(dbObjects);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<DBObjectReadDto>>> Search(
            [FromQuery] string? objectName,
            [FromQuery] int? objectTypeId,
            [FromQuery] int? databaseId,
            [FromQuery] int? applicationId,
            [FromQuery] string? schema,
            [FromQuery] string? description,
            [FromQuery] bool? isActive)
        {
            var dbObjects = await _dbObjectService.SearchAsync(objectName, objectTypeId, databaseId, applicationId, schema, description, isActive);
            return Ok(dbObjects);
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            var count = await _dbObjectService.GetCountAsync();
            return Ok(count);
        }

        [HttpPost]
        public async Task<ActionResult<DBObjectReadDto>> Create(DBObjectCreateDto dbObjectDto)
        {
            var createdDbObject = await _dbObjectService.CreateAsync(dbObjectDto);
            return CreatedAtAction(nameof(GetById), new { id = createdDbObject.Id }, createdDbObject);
        }

        [HttpPut]
        public async Task<IActionResult> Update(DBObjectUpdateDto dbObjectDto)
        {
            try
            {
                await _dbObjectService.UpdateAsync(dbObjectDto);
                return Ok(dbObjectDto);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _dbObjectService.DeleteAsync(id);
                return Ok(new { Message = "DB Object deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}