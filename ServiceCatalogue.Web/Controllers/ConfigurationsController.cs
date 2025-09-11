using ServiceCatalogue.Business.Dtos.ConfigurationDtos;
using ServiceCatalogue.Web.Models.Dtos.Configuration;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class ConfigurationsController : Controller
    {
        private readonly ConfigurationService _configurationService;
        public ConfigurationsController(ConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var apps = await _configurationService.GetAllAppsAsync();
                var accounts = await _configurationService.GetAllAccountsAsync();

                var emailsettingOptions = await _configurationService.GetAllEmailSettingsAsync();

                var viewModel = new ConfigurationVM
                {
                    AppOptions = apps.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.AppName
                    }),
                    AccountOptions = accounts.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.Name
                    }),
                    EmailOptions = emailsettingOptions.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.Emp_Name
                    })
                };
                return View(viewModel);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllConfigurations()
        {
            var configurations = await _configurationService.GetAllConfigurationsAsync();
            return Ok(configurations);
        }

        [HttpGet]
        public async Task<IActionResult> GetConfigurationsCount()
        {
            var count = await _configurationService.GetConfigurationsCountAsync();
            return Ok(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetConfigurationById(int id)
        {
            try
            {
                var configuration = await _configurationService.GetConfigurationByIdAsync(id);
                return Ok(configuration);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateConfiguration([FromBody] ConfigurationSettingsCreateDto configurationData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdConfiguration = await _configurationService.CreateConfigurationAsync(configurationData);
                return CreatedAtAction(nameof(GetConfigurationById), new { id = createdConfiguration.Id }, createdConfiguration);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateConfiguration([FromBody] ConfigurationSettingsUpdateDto configurationData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _configurationService.UpdateConfigurationAsync(configurationData);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteConfiguration(int id)
        {
            try
            {
                await _configurationService.DeleteConfigurationAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // Add new search endpoint
        //[HttpGet]
        //public async Task<IActionResult> SearchConfigurations(
        //    string configurationSettingName = null,
        //    int? accountId = null,
        //    int? applicationId = null,
        //    string senderEmail = null,
        //    string smtpServer = null,
        //    int? smtpPort = null,
        //    string toEmailId = null,
        //    string ccEmailId = null,
        //    string targetStartTime = null,
        //    bool? isActive = null,
        //    string linkedEmails = null)
        //{
        //    try
        //    {
        //        var result = await _configurationService.SearchConfigurationsAsync(
        //            configurationSettingName,
        //            accountId,
        //            applicationId,
        //            senderEmail,
        //            smtpServer,
        //            smtpPort,
        //            toEmailId,
        //            ccEmailId,
        //            targetStartTime,
        //            isActive,
        //            linkedEmails);

        //        return Ok(new { success = true, data = result });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { success = false, message = "An error occurred while searching configurations.", error = ex.Message });
        //    }
        //}

        //    [HttpGet("SearchConfigurations")]
        //    public async Task<IActionResult> SearchConfigurations(
        //string configurationSettingName = null,
        //int? accountId = null,
        //int? applicationId = null,
        //string senderEmail = null,
        //string smtpServer = null,
        //int? smtpPort = null,
        //string toEmailId = null,
        //string ccEmailId = null,
        //string targetStartTime = null,
        //bool? isActive = null,
        //string linkedEmails = null)
        //    {
        //        try
        //        {
        //            var result = await _configurationService.SearchConfigurationsAsync(
        //                configurationSettingName,
        //                accountId,
        //                applicationId,
        //                senderEmail,
        //                smtpServer,
        //                smtpPort,
        //                toEmailId,
        //                ccEmailId,
        //                targetStartTime,
        //                isActive,
        //                linkedEmails);

        //            var resultList = result?.ToList() ?? new List<ConfigurationSettingsReadDto>();

        //            // Return consistent response structure for the View layer
        //            return Ok(new
        //            {
        //                success = true,
        //                data = resultList,
        //                message = resultList.Any()
        //                    ? $"Found {resultList.Count} configuration(s) matching your search criteria"
        //                    : "No configurations found matching your search criteria"
        //            });
        //        }
        //        catch (UnauthorizedAccessException)
        //        {
        //            return Unauthorized(new
        //            {
        //                success = false,
        //                message = "You are not authorized to perform this search",
        //                data = new List<ConfigurationSettingsReadDto>()
        //            });
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"ConfigurationsController SearchConfigurations Error: {ex.Message}");
        //            return StatusCode(500, new
        //            {
        //                success = false,
        //                message = "An error occurred while searching configurations. Please try again later.",
        //                data = new List<ConfigurationSettingsReadDto>()
        //            });
        //        }
        //    }


        [HttpGet]
        public async Task<IActionResult> SearchConfigurations(
        string configurationSettingName = null,
        int? accountId = null,
        int? applicationId = null,
        string senderEmail = null,
        string smtpServer = null,
        int? smtpPort = null,
        string toEmailId = null,
        string ccEmailId = null,
        string targetStartTime = null,
        bool? isActive = null,
        string linkedEmails = null)
        {
            try
            {
                var result = await _configurationService.SearchConfigurationsAsync(
                    configurationSettingName,
                    accountId,
                    applicationId,
                    senderEmail,
                    smtpServer,
                    smtpPort,
                    toEmailId,
                    ccEmailId,
                    targetStartTime,
                    isActive,
                    linkedEmails);

                var resultList = result?.ToList() ?? new List<ConfigurationSettingsReadDto>();

                // Return consistent response structure for the View layer
                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} configuration(s) matching your search criteria"
                        : "No configurations found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<ConfigurationSettingsReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching configurations. Please try again later.",
                    data = new List<ConfigurationSettingsReadDto>(),
                    error = ex.Message // Include this for debugging
                });
            }
        }

        [HttpGet("TestEndpoint")]
        public IActionResult TestEndpoint()
        {
            return Ok(new { message = "Test endpoint works!", timestamp = DateTime.Now });
        }
    }
}
