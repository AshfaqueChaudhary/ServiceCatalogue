using ServiceCatalogue.Business.Dtos.DBObjectTypeDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class DBObjectTypesController : Controller
    {
        private readonly DBObjectTypesService _dbObjectTypesService;

        public DBObjectTypesController(DBObjectTypesService dbObjectTypesService)
        {
            _dbObjectTypesService = dbObjectTypesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDBObjectTypes()
        {
            var dbObjectTypes = await _dbObjectTypesService.GetAllDBObjectTypesAsync();
            return Json(dbObjectTypes);
        }

        [HttpGet]
        public async Task<IActionResult> GetDBObjectTypesCount()
        {
            var count = await _dbObjectTypesService.GetDBObjectTypesCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetDBObjectTypeById(int id)
        {
            try
            {
                var dbObjectType = await _dbObjectTypesService.GetDBObjectTypeByIdAsync(id);
                return Json(dbObjectType);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDBObjectType([FromBody] DBObjectTypeCreateDto dbObjectTypeData)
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

                dbObjectTypeData.CreatedBy = userId;
                var createdDBObjectType = await _dbObjectTypesService.CreateDBObjectTypeAsync(dbObjectTypeData);
                return Ok(createdDBObjectType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDBObjectType([FromBody] DBObjectTypeUpdateDto dbObjectTypeData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (!string.IsNullOrEmpty(userName) && int.TryParse(userName, out int userId))
                {
                    dbObjectTypeData.LastUpdatedUser = userId;
                }

                await _dbObjectTypesService.UpdateDBObjectTypeAsync(dbObjectTypeData);
                return Ok(dbObjectTypeData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDBObjectType(int id)
        {
            try
            {
                await _dbObjectTypesService.DeleteDBObjectTypeAsync(id);
                return Ok(new { Message = "DB Object Type deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
