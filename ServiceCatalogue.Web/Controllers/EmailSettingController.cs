using ServiceCatalogue.Business.Dtos.EmailDtos;
using ServiceCatalogue.Web.Models.Dtos.EmailSetting;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class EmailSettingController : Controller
    {
        private readonly EmailSettingService _emailSettingService;
        public EmailSettingController(EmailSettingService emailSettingService)
        {
            _emailSettingService = emailSettingService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var configurationOptions = await _emailSettingService.GetAllConfigurationsAsync();

                var viewModel = new EmailSettingVM
                {
                    ConfigurationOptions = configurationOptions.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.ConfigurationSettingName
                    })
                };
                return View(viewModel);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmailSettings()
        {
            var emailSettings = await _emailSettingService.GetAllEmailSettingsAsync();
            return Ok(emailSettings);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmailSettingsCount()
        {
            var count = await _emailSettingService.GetEmailSettingsCountAsync();
            return Ok(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetEmailSettingById(int id)
        {
            var emailSetting = await _emailSettingService.GetEmailSettingByIdAsync(id);
            return Ok(emailSetting);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmailSetting([FromBody] EmailSettingsCreateDto emailSettingData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdEmailSetting = await _emailSettingService.CreateEmailSettingAsync(emailSettingData);
                return CreatedAtAction(nameof(GetEmailSettingById), new { id = createdEmailSetting.Id }, createdEmailSetting);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmailSetting([FromBody] EmailSettingsUpdateDto emailSettingData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _emailSettingService.UpdateEmailSettingAsync(emailSettingData);
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteEmailSetting(int id)
        {
            try
            {
                await _emailSettingService.DeleteEmailSettingAsync(id);
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchEmailSettings(
            string emailName = null,
            string emp_No = null,
            string emp_Name = null,
            bool? status = null,
            string linkedConfigurations = null)
        {
            try
            {
                var result = await _emailSettingService.SearchEmailSettingsAsync(
                    emailName, emp_No, emp_Name, status, linkedConfigurations);

                var resultList = result?.ToList() ?? new List<EmailSettingsReadDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} email setting(s) matching your search criteria"
                        : "No email settings found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<EmailSettingsReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching email settings. Please try again later.",
                    data = new List<EmailSettingsReadDto>(),
                    error = ex.Message
                });
            }
        }
    }
}
