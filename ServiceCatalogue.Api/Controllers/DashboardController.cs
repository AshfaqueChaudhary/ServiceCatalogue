using ServiceCatalogue.Business.Dtos.DashBoardDtos; // للـ DTOs
using ServiceCatalogue.Business.Services.DashBoardServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize] // لو عايز تأمين، شيل التعليق
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            try
            {
                var dashboardData = await _dashboardService.GetDashboardDataAsync();
                return Ok(dashboardData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("searchByEverything")]
        public async Task<IActionResult> SearchDashboard(
            [FromQuery] List<string> serverNames,
            [FromQuery] List<string> serverIPs,
            [FromQuery] List<string> domainNames,
            [FromQuery] List<string> applicationNames,
            [FromQuery] List<int> applicationTypeIds,
            [FromQuery] List<string> accountNames,
            [FromQuery] List<string> serverOwnerNames,
            [FromQuery] List<string> applicationTypeNames,
            [FromQuery] List<string> serverOsVersions,
            [FromQuery] List<string> serverZoneNames,
            [FromQuery] List<string> databaseNames,
            [FromQuery] List<string> serverEnvNames,
            [FromQuery] List<string> serverTypeNames,
            [FromQuery] string description = null)
        {
            try
            {
                var criteria = new DashboardSearchCriteriaDto
                {
                    ServerNames = serverNames,
                    ServerIPs = serverIPs,
                    DomainNames = domainNames,
                    ApplicationNames = applicationNames,
                    ApplicationTypeIds = applicationTypeIds,
                    AccountNames = accountNames,
                    ServerOwnerNames = serverOwnerNames,
                    ApplicationTypeNames = applicationTypeNames,
                    ServerOsVersions = serverOsVersions,
                    ServerZoneNames = serverZoneNames,
                    DatabaseNames = databaseNames,
                    ServerEnvNames = serverEnvNames,
                    ServerTypeNames = serverTypeNames,
                    Description = description
                };

                var result = await _dashboardService.SearchDashboardAsync(criteria);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching.",
                    error = ex.Message
                });
            }
        }
    }
}