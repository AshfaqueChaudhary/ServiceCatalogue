using ServiceCatalogue.Business.Dtos.EmailDtos;
using ServiceCatalogue.Business.Services;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmailSettingsController : ControllerBase
    {
        private readonly IEmailSettingsService _service;
        private readonly ILogger<EmailSettingsController> _logger;

        public EmailSettingsController(IEmailSettingsService service, ILogger<EmailSettingsController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(EmailSettingsReadDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] EmailSettingsCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create EmailSettings failed due to invalid model state.");
                return BadRequest(ModelState);
            }

            try
            {
                string userName = User.Identity?.Name ?? "UnknownUser";
                var result = await _service.AddAsync(dto, userName);
                if (result == null)
                {
                    _logger.LogWarning("EmailSettings creation returned null unexpectedly for user {UserName}.", userName);
                    return BadRequest(new { success = false, message = "Failed to create email setting." });
                }
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Validation error during EmailSettings creation: {ErrorMessage}", ex.Message);
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2601) // Duplicate key
            {
                _logger.LogWarning("Duplicate key error during EmailSettings creation: {ErrorMessage}", ex.Message);
                return BadRequest(new { success = false, message = "Email name already exists." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during EmailSettings creation.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EmailSettingsReadDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmailSettingsUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("فشل تحديث إعدادات البريد للمعرف {Id} بسبب نموذج غير صالح.", dto.Id);
                return BadRequest(ModelState);
            }

            try
            {
                string userName = User.Identity?.Name ?? "مستخدم غير معروف";
                var result = await _service.UpdateAsync(dto.Id, dto, userName);
                return Ok(result);
            }
            catch (KeyNotFoundException knfex)
            {
                _logger.LogWarning("إعدادات البريد بالمعرف {Id} غير موجودة للتحديث.", dto.Id);
                return NotFound(new { success = false, message = knfex.Message });
            }
            catch (ArgumentException argex)
            {
                _logger.LogWarning("خطأ تحقق أثناء تحديث إعدادات البريد للمعرف {Id}: {ErrorMessage}", dto.Id, argex.Message);
                return BadRequest(new { success = false, message = argex.Message });
            }
            catch (DbUpdateConcurrencyException dbcex)
            {
                _logger.LogWarning(dbcex, "تضارب التزامن أثناء تحديث إعدادات البريد للمعرف {Id}.", dto.Id);
                return Conflict(new { success = false, message = "تم تعديل السجل بواسطة مستخدم آخر. الرجاء التحديث وحاول مرة أخرى." });
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2601) // مفتاح مكرر
            {
                _logger.LogWarning("خطأ مفتاح مكرر أثناء تحديث إعدادات البريد للمعرف {Id}: {ErrorMessage}", dto.Id, ex.Message);
                return BadRequest(new { success = false, message = "اسم البريد موجود بالفعل." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ غير متوقع أثناء تحديث إعدادات البريد للمعرف {Id}.", dto.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "حدث خطأ غير متوقع." });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool deleted = await _service.DeleteAsync(id);
                if (!deleted)
                {
                    _logger.LogWarning("EmailSettings with ID {Id} not found for deletion.", id);
                    return NotFound(new { success = false, message = "Email settings not found." });
                }
                return NoContent(); // Success
            }
            catch (DbUpdateException dbuex) // Catch potential foreign key issues
            {
                _logger.LogError(dbuex, "Database error during EmailSettings deletion for ID {Id}. Might be in use.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "Could not delete the setting. It might be referenced by other data." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during EmailSettings deletion for ID {Id}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EmailSettingsReadDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                {
                    _logger.LogInformation("EmailSettings with ID {Id} not found.", id);
                    return NotFound(new { success = false, message = $"Email Setting with ID {id} not found." });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting EmailSettings with ID {Id}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EmailSettingsReadDto>))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting all EmailSettings.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet("count")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTotalCount()
        {
            try
            {
                var result = await _service.GetEmailsCountsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting total EmailSettings count.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet("active-count")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetActiveCount()
        {
            try
            {
                var result = await _service.GetEmailsCountAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting active EmailSettings count.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchEmailSettings(
            [FromQuery] string emailName = null,
            [FromQuery] string emp_No = null,
            [FromQuery] string emp_Name = null,
            [FromQuery] bool? status = null,
            [FromQuery] string linkedConfigurations = null)
        {
            try
            {
                var criteria = new EmailSettingsSearchCriteriaDto
                {
                    EmailName = emailName,
                    Emp_No = emp_No,
                    Emp_Name = emp_Name,
                    Status = status,
                    LinkedConfigurations = linkedConfigurations
                };

                var result = await _service.SearchAsync(criteria);
                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching email settings");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching email settings.",
                    error = ex.Message
                });
            }
        }
    }
}