using ServiceCatalogue.Business.Dtos.ServerOsDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class OSNameController : Controller
    {
        private readonly OSNameService _osNameService;

        public OSNameController(OSNameService oSNameService)
        {
            _osNameService = oSNameService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOS()
        {
            var osList = await _osNameService.GetAllOSAsync();
            return Json(osList);
        }

        [HttpGet]
        public async Task<IActionResult> GetOSCount()
        {
            var count = await _osNameService.GetOSCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetOSById(int id)
        {
            try
            {
                var osName = await _osNameService.GetOSByIdAsync(id);
                return Json(osName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateOS([FromBody] TblServerOCreateDto osData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdOsName = await _osNameService.CreateOSAsync(osData);
                return CreatedAtAction(nameof(GetOSById), new { id = createdOsName.Id }, createdOsName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOS([FromBody] TblServerOUpdateDto osData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _osNameService.UpdateOSAsync(osData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteOS(int id)
        {
            try
            {
                await _osNameService.DeleteOSAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
