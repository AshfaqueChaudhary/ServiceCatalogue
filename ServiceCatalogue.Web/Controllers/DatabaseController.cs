using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Web.Models.Dtos.Database;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly DatabaseService _databaseService;

        public DatabaseController(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }
        public async Task<IActionResult> Index()
        {
            //old
            //var viewModel = new DatabaseVM
            //{
            //    ServerOptions = (await _databaseService.GetAllServersAsync())
            //    .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.ServerName })
            //};

            //new
            //var servers = await _databaseService.GetAllServersAsync();
            var servers = (await _databaseService.GetAllServersAsync()).Where(s => s.ServerTypeId == 2).ToList();

            var viewModel = new DatabaseVM
            {
                ServerOptions = servers.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.ServerName} ({s.ServerIP})"
                })
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDatabases()
        {
            var databases = await _databaseService.GetAllDatabasesAsync();
            return Json(databases);
        }

        [HttpGet]
        public async Task<IActionResult> GetDatabasesCount()
        {
            var counts = await _databaseService.GetDatabasesCountAsync();
            return Json(counts);
        }

        [HttpGet]
        public async Task<IActionResult> GetDatabaseById(int id)
        {
            try
            {
                var database = await _databaseService.GetDatabaseByIdAsync(id);
                return Json(database);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateDatabase([FromBody] TblDatabaseCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                //for User ID
                var userName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(userName))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }
                // Convert the user name to an integer
                if (!int.TryParse(userName, out int userId))
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }
                dto.CreatedBy = userId;
                //for User ID

                await _databaseService.CreateDatabaseAsync(dto);
                return Ok(dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { message = "An error occurred while creating the database.", error = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDatabase([FromBody] TblDatabaseUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                //for User ID
                var userName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(userName))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }
                // Convert the user name to an integer
                if (!int.TryParse(userName, out int userId))
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }
                dto.LastUpdatedBy = userId;
                //for User ID

                await _databaseService.UpdateDatabaseAsync(dto);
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
        [HttpDelete]
        public async Task<IActionResult> DeleteDatabase(int id)
        {
            try
            {
                await _databaseService.DeleteDatabaseAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // Add the search endpoint
        [HttpGet]
        public async Task<IActionResult> SearchDatabases(
            string dbName = null,
            string dbDesc = null,
            int? dbTypeId = null,
            int? serverId = null,
            bool? isActive = null,
            bool? dbNeedToMoveToRac = null,
            bool? dbMovedToRac = null)
        {
            try
            {
                var result = await _databaseService.SearchDatabasesAsync(
                    dbName, dbDesc, dbTypeId, serverId, isActive, dbNeedToMoveToRac, dbMovedToRac);

                var resultList = result?.ToList() ?? new List<TblDatabaseReadDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} database(s) matching your search criteria"
                        : "No databases found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<TblDatabaseReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching databases. Please try again later.",
                    data = new List<TblDatabaseReadDto>(),
                    error = ex.Message
                });
            }
        }
    }
}
