using ServiceCatalogue.Business.Dtos.DBObjectTypeDtos;
using ServiceCatalogue.Business.Services.DBObjectTypeServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DBObjectTypeController : ControllerBase
    {
        private readonly IDBObjectTypeService _dbObjectTypeService;

        public DBObjectTypeController(IDBObjectTypeService dbObjectTypeService)
        {
            _dbObjectTypeService = dbObjectTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DBObjectTypeReadDto>>> GetAll()
        {
            var dbObjectTypes = await _dbObjectTypeService.GetAllAsync();
            return Ok(dbObjectTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DBObjectTypeReadDto>> GetById(int id)
        {
            var dbObjectType = await _dbObjectTypeService.GetByIdAsync(id);
            if (dbObjectType == null)
                return NotFound();

            return Ok(dbObjectType);
        }

        [HttpGet("search/{keyword}")]
        public async Task<ActionResult<IEnumerable<DBObjectTypeReadDto>>> Search(string keyword)
        {
            var dbObjectTypes = await _dbObjectTypeService.SearchByKeywordAsync(keyword);
            return Ok(dbObjectTypes);
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            var count = await _dbObjectTypeService.GetCountAsync();
            return Ok(count);
        }

        [HttpPost]
        public async Task<ActionResult<DBObjectTypeReadDto>> Create(DBObjectTypeCreateDto dbObjectTypeDto)
        {
            try
            {
                var createdDbObjectType = await _dbObjectTypeService.CreateAsync(dbObjectTypeDto);
                return CreatedAtAction(nameof(GetById), new { id = createdDbObjectType.Id }, createdDbObjectType);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(DBObjectTypeUpdateDto dbObjectTypeDto)
        {
            try
            {
                await _dbObjectTypeService.UpdateAsync(dbObjectTypeDto);
                return Ok(dbObjectTypeDto);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _dbObjectTypeService.DeleteAsync(id);
                return Ok(new { Message = "DB Object Type deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
