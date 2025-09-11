using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class ServerEnvTypesController : Controller
    {
        private readonly ServerEnvTypesService _serverEnvTypesService;

        public ServerEnvTypesController(ServerEnvTypesService serverEnvTypesService)
        {
            _serverEnvTypesService = serverEnvTypesService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServerEnvTypes()
        {
            var lstServerEnvTypes = await _serverEnvTypesService.GetAllServerEnvTypesAsync();
            return Json(lstServerEnvTypes);
        }
        [HttpGet]
        public async Task<IActionResult> GetServerEnvTypeCount()
        {
            var count = await _serverEnvTypesService.GetServerEnvTypeCountAsync();
            return Json(count);
        }
        [HttpGet]
        public async Task<IActionResult> GetServerEnvTypeById(int id)
        {
            try
            {
                var serverEnvType = await _serverEnvTypesService.GetServerEnvTypeByIdAsync(id);
                return Json(serverEnvType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateServerEnvType([FromBody] TblServerEnvCreateDto serverEnvTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdServerEnvType = await _serverEnvTypesService.CreateServerEnvTypeAsync(serverEnvTypeData);
                return CreatedAtAction(nameof(GetServerEnvTypeById), new { id = createdServerEnvType.Id }, createdServerEnvType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateServerEnvType([FromBody] TblServerEnvUpdateDto serverEnvTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _serverEnvTypesService.UpdateServerEnvTypeAsync(serverEnvTypeData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteServerEnvType(int id)
        {
            try
            {
                await _serverEnvTypesService.DeleteServerEnvTypeAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
