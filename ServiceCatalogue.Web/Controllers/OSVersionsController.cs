using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class OSVersionsController : Controller
    {
        private readonly OSVersionsService _osVersionsService;

        public OSVersionsController(OSVersionsService osVersionsService)
        {
            _osVersionsService = osVersionsService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOSVer()
        {
            var osList = await _osVersionsService.GetAllOSVersionsAsync();
            return Json(osList);
        }

        [HttpGet]
        public async Task<IActionResult> GetOSVerCount()
        {
            var count = await _osVersionsService.GetOSVersionsCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetOSVerById(int id)
        {
            try
            {
                var osVerName = await _osVersionsService.GetOSVersionsByIdAsync(id);
                return Json(osVerName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOSVer([FromBody] ServerOsVersionCreateDto osVerData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdOsVerName = await _osVersionsService.CreateOSVersionsAsync(osVerData);
                return CreatedAtAction(nameof(GetOSVerById), new { id = createdOsVerName.Id }, createdOsVerName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOSVer([FromBody] ServerOsVersionUpdateDto osVerData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _osVersionsService.UpdateOSVersionsAsync(osVerData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteOSVer(int id)
        {
            try
            {
                await _osVersionsService.DeleteOSVersionsAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
