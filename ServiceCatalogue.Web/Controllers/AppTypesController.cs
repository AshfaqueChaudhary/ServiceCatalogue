using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class AppTypesController : Controller
    {
        private readonly AppTypesService _appTypesService;

        public AppTypesController(AppTypesService appTypesService)
        {
            _appTypesService = appTypesService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAppTypes()
        {
            var lstAppTypes = await _appTypesService.GetAllAppTypesAsync();
            return Json(lstAppTypes);
        }

        [HttpGet]
        public async Task<IActionResult> GetAppTypeCount()
        {
            var count = await _appTypesService.GetAppTypeCountAsync();
            return Json(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetAppTypeById(int id)
        {
            try
            {
                var appType = await _appTypesService.GetAppTypeByIdAsync(id);
                return Json(appType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppType([FromBody] ApplicationTypeCreateDto appTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdAppType = await _appTypesService.CreateAppTypeAsync(appTypeData);
                return CreatedAtAction(nameof(GetAppTypeById), new { id = createdAppType.Id }, createdAppType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAppType([FromBody] ApplicationTypeUpdateDto appTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _appTypesService.UpdateAppTypeAsync(appTypeData);
                return Ok(appTypeData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAppType(int id)
        {
            try
            {
                await _appTypesService.DeleteAppTypeAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
