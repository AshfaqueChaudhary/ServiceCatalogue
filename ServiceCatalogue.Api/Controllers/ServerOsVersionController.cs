using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.Business.Services.ServerOsVerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class ServerOsVersionController : ControllerBase
    {
        private readonly IServerOsVersionService _service;

        // حقن الخدمة عبر الـ Dependency Injection
        public ServerOsVersionController(IServerOsVersionService service)
        {
            _service = service;
        }

        /// <summary>
        /// إنشاء سجل جديد لـ Server OS Version.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServerOsVersionCreateDto dto)
        {
            try
            {
                await _service.CreateAsync(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                // يمكن هنا تسجيل الخطأ (Logging)
                return StatusCode(500, new { message = "حدث خطأ أثناء الإضافة", details = ex.Message });
            }
        }

        /// <summary>
        /// تحديث سجل موجود لـ Server OS Version.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ServerOsVersionUpdateDto dto)
        {
            try
            {
                await _service.UpdateAsync(dto);
                return Ok(dto);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء التحديث", details = ex.Message });
            }
        }

        /// <summary>
        /// حذف سجل لـ Server OS Version بواسطة الـ Id.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { Error = "The ID is invalid." });

            var result = await _service.DeleteAsync(id);

            if (result.IsSuccess)
            {
                return NoContent(); // 204 No Content for successful deletion
            }

            // If the server OS version does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The server OS version does not exist." });
            }

            // If the server OS version is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("tblServers", "Servers")
                    .Replace("Cannot delete the server OS version because it is referenced in the", "Cannot delete the server OS version because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            return StatusCode(500, new { Error = "An error occurred while deleting the server OS version: " + result.Message });
        }

        /// <summary>
        /// الحصول على سجل لـ Server OS Version بواسطة الـ Id.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result != null ? Ok(result) : NotFound(new { message = "العنصر غير موجود" });
        }

        /// <summary>
        /// الحصول على جميع سجلات Server OS Version.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var results = await _service.GetAllAsync();
            return Ok(results);
        }

        /// <summary>
        /// البحث عن سجلات Server OS Version بواسطة الاسم أو كلمة مفتاحية.
        /// </summary>
        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> GetByNameOrKeyword(string keyword)
        {
            var results = await _service.GetByNameOrKeywordAsync(keyword);
            return Ok(results);
        }

        /// <summary>
        /// الحصول على عدد سجلات Server OS Version.
        /// </summary>
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _service.GetCountsAsync();
            return Ok(count);
        }
    }
}

