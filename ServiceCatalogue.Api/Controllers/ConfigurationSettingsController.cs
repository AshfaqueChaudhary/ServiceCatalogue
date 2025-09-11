using ServiceCatalogue.Business.Dtos.ConfigurationDtos;
using ServiceCatalogue.Business.Services;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConfigurationSettingsController : ControllerBase
    {
        private readonly IConfigurationSettingsService _service;
        private readonly ILogger<ConfigurationSettingsController> _logger;

        public ConfigurationSettingsController(IConfigurationSettingsService service, ILogger<ConfigurationSettingsController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ConfigurationSettingsReadDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)] // If EmailSettingId not found
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddConfigurations([FromBody] ConfigurationSettingsCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("AddConfigurations failed due to invalid model state.");
                return BadRequest(ModelState);
            }

            try
            {
                string userName = User.Identity?.Name ?? "UnknownUser";
                var createdResults = new List<ConfigurationSettingsReadDto>();

                try
                {
                    var result = await _service.CreateConfigurationSettingsAsync(dto, userName);
                    if (result != null)
                    {
                        createdResults.Add(result);
                    }
                }
                catch (KeyNotFoundException knfex) // EmailSetting ID not found
                {
                    _logger.LogWarning("Failed to create ConfigurationSettings: {ErrorMessage}", knfex.Message);
                    ModelState.AddModelError(nameof(dto.EmailSettingIds), knfex.Message);
                    return NotFound(ModelState); // 404 is appropriate as a reference wasn't found
                }
                catch (ArgumentException argex) // Other validation errors from service
                {
                    _logger.LogWarning("Validation error during ConfigurationSettings creation: {ErrorMessage}", argex.Message);
                    return BadRequest(new { success = false, message = argex.Message });
                }


                if (createdResults.Any())
                {
                    //return CreatedAtAction(nameof(GetAll), null, createdResults);
                    return Ok(createdResults.First());
                }

                return BadRequest(new { success = false, message = "No configurations were created successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during ConfigurationSettings creation.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConfigurationSettingsReadDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                {
                    _logger.LogInformation("ConfigurationSettings with ID {Id} not found.", id);
                    return NotFound(new { success = false, message = $"Configuration Setting with ID {id} not found." });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting ConfigurationSettings with ID {Id}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ConfigurationSettingsReadDto>))]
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
                _logger.LogError(ex, "An unexpected error occurred while getting all ConfigurationSettings.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ConfigurationSettingsReadDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)] // For Concurrency
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] ConfigurationSettingsUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Update ConfigurationSettings failed due to invalid model state.");
                return BadRequest(ModelState);
            }

            try
            {
                string userName = User.Identity?.Name ?? "UnknownUser";
                int id = dto.Id;

                var result = await _service.UpdateConfigurationSettingsAsync(id, dto, userName);

                return Ok(result);
            }
            catch (KeyNotFoundException knfex)
            {
                _logger.LogWarning("Failed to update ConfigurationSettings {Id}: {ErrorMessage}", dto.Id, knfex.Message);
                bool isMainEntityNotFound = knfex.Message.Contains("ConfigurationSettings");

                if (isMainEntityNotFound)
                {
                    return NotFound(new { success = false, message = knfex.Message });
                }
                else
                {
                    ModelState.AddModelError(nameof(dto.EmailSettingIds), knfex.Message);
                    return NotFound(ModelState);
                }
            }
            catch (DbUpdateConcurrencyException dbcex)
            {
                _logger.LogWarning(dbcex, "Concurrency conflict during ConfigurationSettings update for ID {Id}.", dto.Id);
                return Conflict(new { success = false, message = "The record was modified by another user. Please refresh and try again." });
            }
            catch (ArgumentException argex)
            {
                _logger.LogWarning("Validation error during ConfigurationSettings update for ID {Id}: {ErrorMessage}", dto.Id, argex.Message);
                return BadRequest(new { success = false, message = argex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during ConfigurationSettings update for ID {Id}.", dto.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }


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

            // If the configuration settings do not exist
            if (result.Message.Contains("does not exist"))
            {
                _logger.LogWarning("Configuration settings with ID {Id} do not exist for deletion.", id);
                return NotFound(new { Error = "The configuration settings do not exist." });
            }

            // If the configuration settings are referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English
                string translatedMessage = result.Message
                    .Replace("EmailConfigurations", "Email Configurations")
                    .Replace("Cannot delete the configuration settings because it is referenced in the", "Cannot delete the configuration settings because they are referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                _logger.LogWarning("Cannot delete configuration settings with ID {Id} because they are referenced in: {Message}", id, translatedMessage);
                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            _logger.LogError("An error occurred while deleting the configuration settings with ID {Id}: {Message}", id, result.Message);
            return StatusCode(500, new { Error = "An error occurred while deleting the configuration settings: " + result.Message });
        }

        [HttpGet("count")] // Renamed for clarity
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTotalCount()
        {
            try
            {
                var result = await _service.GetConfigurationCountsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting total ConfigurationSettings count.");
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
                var result = await _service.GetConfigurationCountAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while getting active ConfigurationSettings count.");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "An unexpected error occurred." });
            }
        }

        //columns based search
        //[HttpGet("search")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ConfigurationSettingsReadDto>))]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> SearchConfigurations(
        //    [FromQuery] string configurationSettingName = null,
        //    [FromQuery] int? accountId = null,
        //    [FromQuery] int? applicationId = null,
        //    [FromQuery] string senderEmail = null,
        //    [FromQuery] string smtpServer = null,
        //    [FromQuery] int? smtpPort = null,
        //    [FromQuery] string toEmailId = null,
        //    [FromQuery] string ccEmailId = null,
        //    [FromQuery] string targetStartTime = null,
        //    [FromQuery] bool? isActive = null,
        //    [FromQuery] string linkedEmails = null)
        //{
        //    try
        //    {
        //        var criteria = new ConfigurationSettingsSearchCriteriaDto
        //        {
        //            ConfigurationSettingName = configurationSettingName,
        //            AccountId = accountId,
        //            ApplicationId = applicationId,
        //            SenderEmail = senderEmail,
        //            SMTP_Server = smtpServer,
        //            SMTP_Port = smtpPort,
        //            ToEmailId = toEmailId,
        //            CCEmailId = ccEmailId,
        //            TargetStartTime = targetStartTime,
        //            IsActive = isActive,
        //            LinkedEmails = linkedEmails
        //        };

        //        var result = await _service.SearchAsync(criteria);

        //        return Ok(new
        //        {
        //            success = true,
        //            data = result
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "An error occurred while searching configuration settings.");
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while searching configuration settings.",
        //            error = ex.Message
        //        });
        //    }
        //}

        //columns based search
        [HttpGet("search")]
        public async Task<IActionResult> SearchConfigurations(
            [FromQuery] string configurationSettingName = null,
            [FromQuery] int? accountId = null,
            [FromQuery] int? applicationId = null,
            [FromQuery] string senderEmail = null,
            [FromQuery] string smtpServer = null,
            [FromQuery] int? smtpPort = null,
            [FromQuery] string toEmailId = null,
            [FromQuery] string ccEmailId = null,
            [FromQuery] string targetStartTime = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] string linkedEmails = null)
        {
            try
            {
                var criteria = new ConfigurationSettingsSearchCriteriaDto
                {
                    ConfigurationSettingName = configurationSettingName,
                    AccountId = accountId,
                    ApplicationId = applicationId,
                    SenderEmail = senderEmail,
                    SMTP_Server = smtpServer,
                    SMTP_Port = smtpPort,
                    ToEmailId = toEmailId,
                    CCEmailId = ccEmailId,
                    TargetStartTime = targetStartTime,
                    IsActive = isActive,
                    LinkedEmails = linkedEmails
                };

                var result = await _service.SearchAsync(criteria);
                var resultList = result?.ToList() ?? new List<ConfigurationSettingsReadDto>();

                if (resultList.Any())
                {
                    return Ok(new
                    {
                        isSuccess = true,
                        data = resultList,
                        message = $"Found {resultList.Count} configuration(s) matching your search criteria",
                        statusCode = 200
                    });
                }
                else
                {
                    return Ok(new
                    {
                        isSuccess = true,
                        data = resultList,
                        message = "No configurations found matching your search criteria",
                        statusCode = 200
                    });
                }
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new
                {
                    isSuccess = false,
                    data = new List<ConfigurationSettingsReadDto>(),
                    message = $"Invalid search criteria: {argEx.Message}",
                    statusCode = 400
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isSuccess = false,
                    data = new List<ConfigurationSettingsReadDto>(),
                    message = "An error occurred while searching configuration settings. Please try again later.",
                    statusCode = 500
                });
            }
        }
    }
}