using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.Business.Services.ServerOwnerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class ServerOwnerController : ControllerBase
    {
        private readonly IServerOwnerService _service;

        // حقن الخدمة عبر الـ Dependency Injection
        public ServerOwnerController(IServerOwnerService service)
        {
            _service = service;
        }

        /// <summary>
        /// إنشاء سجل جديد لـ Server Owner.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServerOwnerCreateDto dto)
        {
            try
            {
                await _service.CreateAsync(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                // يمكن هنا إضافة تسجيل (Logging) للخطأ
                return StatusCode(500, new { message = "حدث خطأ أثناء الإضافة", details = ex.Message });
            }
        }

        /// <summary>
        /// تحديث سجل موجود لـ Server Owner.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ServerOwnerUpdateDto dto)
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
        /// حذف سجل لـ Server Owner بواسطة الـ Id.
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

            // If the server owner does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The server owner does not exist." });
            }

            // If the server owner is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("tblServers", "Servers")
                    .Replace("Cannot delete the server owner because it is referenced in the", "Cannot delete the server owner because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            return StatusCode(500, new { Error = "An error occurred while deleting the server owner: " + result.Message });
        }

        /// <summary>
        /// الحصول على سجل لـ Server Owner بواسطة الـ Id.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result != null ? Ok(result) : NotFound(new { message = "العنصر غير موجود" });
        }

        /// <summary>
        /// الحصول على جميع سجلات Server Owner.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var results = await _service.GetAllAsync();
            return Ok(results);
        }

        /// <summary>
        /// البحث عن سجلات Server Owner بواسطة الاسم أو كلمة مفتاحية.
        /// </summary>
        [HttpGet("search/{keyword}")]
        public async Task<IActionResult> GetByNameOrKeyword(string keyword)
        {
            var results = await _service.GetByNameOrKeywordAsync(keyword);
            return Ok(results);
        }

        /// <summary>
        /// الحصول على عدد سجلات Server Owner.
        /// </summary>
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _service.GetCountssAsync();
            return Ok(count);
        }
    }
}
