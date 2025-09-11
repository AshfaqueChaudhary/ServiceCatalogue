using ServiceCatalogue.Business.Dtos.ServerTypeDto;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class ServerTypesController : Controller
    {
        private readonly ServerTypesService _serverTypesService;
        public ServerTypesController(ServerTypesService serverTypesService)
        {
            _serverTypesService = serverTypesService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServerTypes()
        {
            var lstServerTypes = await _serverTypesService.GetAllServerTypesAsync();
            return Json(lstServerTypes);
        }

        [HttpGet]
        public async Task<IActionResult> GetServerTypeCount()
        {
            var count = await _serverTypesService.GetServerTypeCountAsync();
            return Json(count);
        }
        [HttpGet]
        public async Task<IActionResult> GetServerTypeById(int id)
        {
            try
            {
                var serverType = await _serverTypesService.GetServerTypeByIdAsync(id);
                return Json(serverType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateServerType([FromBody] TblServerTypeCreateDto serverTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdServerType = await _serverTypesService.CreateServerTypeAsync(serverTypeData);
                return CreatedAtAction(nameof(GetServerTypeById), new { id = createdServerType.Id }, createdServerType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateServerType([FromBody] TblServerTypeUpdateDto serverTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _serverTypesService.UpdateServerTypeAsync(serverTypeData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteServerType(int id)
        {
            try
            {
                await _serverTypesService.DeleteServerTypeAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
