using ServiceCatalogue.Business.Dtos.ServerZoneDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class ServerZoneController : Controller
    {
        private readonly ServerZoneService _serverZoneService;

        public ServerZoneController(ServerZoneService serverZoneService)
        {
            _serverZoneService = serverZoneService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServerZones()
        {
            var lstserverZones = await _serverZoneService.GetAllServerZonesAsync();
            return Json(lstserverZones);
        }

        [HttpGet]
        public async Task<IActionResult> GetServerZoneCount()
        {
            var count = await _serverZoneService.GetServerZoneCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetServerZoneById(int id)
        {
            try
            {
                var serverZone = await _serverZoneService.GetServerZoneByIdAsync(id);
                return Json(serverZone);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateServerZone([FromBody] CreateServerZoneDto serverZoneData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdServerZone = await _serverZoneService.CreateServerZoneAsync(serverZoneData);
                return CreatedAtAction(nameof(GetServerZoneById), new { id = createdServerZone.Id }, createdServerZone);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateServerZone([FromBody] UpdateServerZoneDto serverZoneData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _serverZoneService.UpdateServerZoneAsync(serverZoneData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteServerZone(int id)
        {
            try
            {
                await _serverZoneService.DeleteServerZoneAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
