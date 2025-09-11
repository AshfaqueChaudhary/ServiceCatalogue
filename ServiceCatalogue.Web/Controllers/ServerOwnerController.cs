using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class ServerOwnerController : Controller
    {
        private readonly ServerOwnerService _serverOwnerService;

        public ServerOwnerController(ServerOwnerService serverOwnerService)
        {
            _serverOwnerService = serverOwnerService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllServerOwners()
        {
            var lstserverOwners = await _serverOwnerService.GetAllServerOwnersAsync();
            return Json(lstserverOwners);
        }

        [HttpGet]
        public async Task<IActionResult> GetServerOwnerCount()
        {
            var count = await _serverOwnerService.GetServerOwnerCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetServerOwnerById(int id)
        {
            try
            {
                var serverOwner = await _serverOwnerService.GetServerOwnerByIdAsync(id);
                return Json(serverOwner);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateServerOwner([FromBody] ServerOwnerCreateDto serverOwnerData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdServerOwner = await _serverOwnerService.CreateServerOwnerAsync(serverOwnerData);
                return CreatedAtAction(nameof(GetServerOwnerById), new { id = createdServerOwner.Id }, createdServerOwner);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateServerOwner([FromBody] ServerOwnerUpdateDto serverOwnerData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _serverOwnerService.UpdateServerOwnerAsync(serverOwnerData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteServerOwner(int id)
        {
            try
            {
                await _serverOwnerService.DeleteServerOwnerAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
