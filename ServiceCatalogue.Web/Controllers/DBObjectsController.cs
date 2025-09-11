using ServiceCatalogue.Business.Dtos.DBObjectDtos;
using ServiceCatalogue.Web.Models.Dtos.DBObjects;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class DBObjectsController : Controller
    {
        private readonly DBObjectsService _dbObjectsService;

        public DBObjectsController(DBObjectsService dbObjectsService)
        {
            _dbObjectsService = dbObjectsService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var databases = await _dbObjectsService.GetAllDatabasesAsync();
                var applications = await _dbObjectsService.GetAllApplicationsAsync();
                var objectTypes = await _dbObjectsService.GetAllDBObjectTypesAsync();

                //var viewModel = new DBObjectsVM
                //{
                //    DatabaseOptions = databases.Select(d => new SelectListItem
                //    {
                //        Value = ((dynamic)d).id.ToString(),
                //        Text = $"{((dynamic)d).dbName} ({((dynamic)d).serverName ?? "Unknown Server"})"
                //    }),
                //    ApplicationOptions = applications.Select(a => new SelectListItem
                //    {
                //        Value = ((dynamic)a).id.ToString(),
                //        Text = ((dynamic)a).appName
                //    })
                //};

                var viewModel = new DBObjectsVM
                {
                    DatabaseOptions = databases.Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = $"{d.DbName} ({d.ServerName ?? "Unknown Server"})"
                    }),
                    ApplicationOptions = applications.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.AppName
                    }),
                    ObjectTypeOptions = objectTypes.Select(ot => new SelectListItem
                    {
                        Value = ot.Id.ToString(),
                        Text = ot.ObjectTypeName
                    })
                    //ObjectTypeOptions = objectTypes.Where(ot => ot.Id > 0).Select(ot => new SelectListItem
                    //{
                    //    Value = ot.Id.ToString(),
                    //    Text = ot.ObjectTypeName
                    //})
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDBObjects()
        {
            try
            {
                var dbObjects = await _dbObjectsService.GetAllDBObjectsAsync();
                return Json(new { success = true, data = dbObjects });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllDBObjects: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDBObjectsByApplication(int applicationId)
        {
            try
            {
                var dbObjects = await _dbObjectsService.GetDBObjectsByApplicationAsync(applicationId);
                return Json(new { success = true, data = dbObjects });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetDBObjectsByApplication: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        //[HttpGet]
        //public async Task<IActionResult> SearchDBObjects(string? objectName, string? objectType, int? databaseId, int? applicationId, bool? isActive)
        //{
        //    var dbObjects = await _dbObjectsService.SearchDBObjectsAsync(objectName, objectType, databaseId, applicationId, isActive);
        //    return Json(new { success = true, data = dbObjects });
        //}

        [HttpGet]
        public async Task<IActionResult> SearchDBObjects(string? objectName, int? objectTypeId, int? databaseId, int? applicationId, string? schema, string? description, bool? isActive)
        {
            try
            {
                var dbObjects = await _dbObjectsService.SearchDBObjectsAsync(objectName, objectTypeId, databaseId, applicationId, schema, description, isActive);
                return Json(new { success = true, data = dbObjects });
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error in SearchDBObjects: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDBObjectsCount()
        {
            try
            {
                var count = await _dbObjectsService.GetDBObjectsCountAsync();
                return Json(count);
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error in GetDBObjectsCount: {ex.Message}");
                return Json(0);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDBObjectById(int id)
        {
            try
            {
                var dbObject = await _dbObjectsService.GetDBObjectByIdAsync(id);
                return Json(dbObject);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDBObject([FromBody] DBObjectCreateDto dbObjectData)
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

                dbObjectData.CreatedBy = userId;
                var createdDBObject = await _dbObjectsService.CreateDBObjectAsync(dbObjectData);
                return Ok(createdDBObject);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDBObject([FromBody] DBObjectUpdateDto dbObjectData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (!string.IsNullOrEmpty(userName) && int.TryParse(userName, out int userId))
                {
                    dbObjectData.LastUpdatedUser = userId;
                }

                await _dbObjectsService.UpdateDBObjectAsync(dbObjectData);
                return Ok(dbObjectData);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDBObject(int id)
        {
            try
            {
                await _dbObjectsService.DeleteDBObjectAsync(id);
                return Ok(new { Message = "DB Object deleted successfully" });
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
