using ServiceCatalogue.Web.Models;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ServiceCatalogue.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly DashboardService _dashboardService;

    public HomeController(ILogger<HomeController> logger, DashboardService dashboardService)
    {
        _logger = logger;
        _dashboardService = dashboardService;
    }


    // [Filters.Authorize]
    //public IActionResult Index()
    public async Task<IActionResult> Index()
    {
        //return View();

        try
        {
            // Get dashboard data
            var dashboardData = await _dashboardService.GetDashboardDataAsync();
            ViewBag.DashboardData = dashboardData; // Pass data to the View
            return View(); // Return the View, not Json
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard data");
            ViewBag.ErrorMessage = "Failed to load dashboard data: " + ex.Message;
            return View();
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardData()
    {
        try
        {
            var dashboardData = await _dashboardService.GetDashboardDataAsync();
            return Json(dashboardData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching dashboard data");
            return StatusCode(500, "Failed to fetch dashboard data");
        }
    }

    //[HttpGet]
    //public async Task<IActionResult> GetActivityData()
    //{
    //    try
    //    {
    //        // Get real activity data from your service
    //        var activityData = await _dashboardService.GetRecentActivitiesAsync(10);
    //        return Json(activityData);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error fetching activity data");
    //        return StatusCode(500, "Failed to fetch activity data");
    //    }
    //}

    [HttpGet]
    public async Task<IActionResult> SearchDashboard(
        string serverName = null,
        string serverIP = null,
        string domainName = null,
        string applicationName = null,
        string databaseName = null,
        string description = null)
    {
        try
        {
            // Convert single parameters to lists for the API
            var serverNames = !string.IsNullOrEmpty(serverName) ? new List<string> { serverName } : null;
            var serverIPs = !string.IsNullOrEmpty(serverIP) ? new List<string> { serverIP } : null;
            var domainNames = !string.IsNullOrEmpty(domainName) ? new List<string> { domainName } : null;
            var applicationNames = !string.IsNullOrEmpty(applicationName) ? new List<string> { applicationName } : null;
            var databaseNames = !string.IsNullOrEmpty(databaseName) ? new List<string> { databaseName } : null;

            var results = await _dashboardService.SearchDashboardAsync(
                serverNames: serverNames,
                serverIPs: serverIPs,
                domainNames: domainNames,
                applicationNames: applicationNames,
                databaseNames: databaseNames,
                description: description
            );

            return Json(new { success = true, data = results });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching dashboard");
            return Json(new { success = false, message = ex.Message });
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult UnderConstruction()
    {
        ViewData["Title"] = "Under Construction";
        ViewBag.DisableDataTables = true;
        return View("~/Views/UnderConstruction/UnderConstruction.cshtml");
    }


}
