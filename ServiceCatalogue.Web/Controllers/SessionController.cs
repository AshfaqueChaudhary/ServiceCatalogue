using Microsoft.AspNetCore.Mvc;
using ServiceCatalogue.Web.Services;
using System.Text.Json;

namespace ServiceCatalogue.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly IPermissionService _permissionService;
        private readonly ILogger<SessionController> _logger;

        public SessionController(IPermissionService permissionService, ILogger<SessionController> logger)
        {
            _permissionService = permissionService;
            _logger = logger;
        }

        [HttpGet("status")]
        public IActionResult GetSessionStatus()
        {
            try
            {
                var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated") == "true";
                if (!isAuthenticated)
                {
                    return Unauthorized(new { isValid = false, message = "Session expired" });
                }

                // Check session timeout (30 minutes)
                var lastActivity = HttpContext.Session.GetString("LastActivity");
                if (string.IsNullOrEmpty(lastActivity))
                {
                    HttpContext.Session.SetString("LastActivity", DateTime.UtcNow.ToString());
                    return Ok(new { isValid = true, shouldShowWarning = false });
                }

                if (DateTime.TryParse(lastActivity, out var lastActivityTime))
                {
                    var timeSinceLastActivity = DateTime.UtcNow - lastActivityTime;
                    var sessionTimeout = TimeSpan.FromMinutes(30);
                    var warningThreshold = TimeSpan.FromMinutes(25); // Show warning 5 minutes before expiry

                    if (timeSinceLastActivity >= sessionTimeout)
                    {
                        HttpContext.Session.Clear();
                        return Unauthorized(new { isValid = false, message = "Session expired" });
                    }

                    var shouldShowWarning = timeSinceLastActivity >= warningThreshold;
                    var remainingTime = sessionTimeout - timeSinceLastActivity;

                    return Ok(new
                    {
                        isValid = true,
                        shouldShowWarning = shouldShowWarning,
                        remainingMinutes = Math.Max(0, (int)remainingTime.TotalMinutes)
                    });
                }

                return Ok(new { isValid = true, shouldShowWarning = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking session status");
                return StatusCode(500, new { isValid = false, message = "Internal server error" });
            }
        }

        [HttpPost("extend")]
        public IActionResult ExtendSession()
        {
            try
            {
                var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated") == "true";
                if (!isAuthenticated)
                {
                    return Unauthorized(new { isValid = false, message = "Session expired" });
                }

                // Update last activity time
                HttpContext.Session.SetString("LastActivity", DateTime.UtcNow.ToString());

                return Ok(new { isValid = true, message = "Session extended successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extending session");
                return StatusCode(500, new { isValid = false, message = "Failed to extend session" });
            }
        }

        [HttpGet("permissions")]
        public async Task<IActionResult> GetUserPermissions()
        {
            try
            {
                var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated") == "true";
                if (!isAuthenticated)
                {
                    return Unauthorized(new { message = "Not authenticated" });
                }

                var userIdStr = HttpContext.Session.GetString("UserId");
                var userTypeIdStr = HttpContext.Session.GetString("UserRole");

                if (int.TryParse(userIdStr, out var userId) && int.TryParse(userTypeIdStr, out var userTypeId))
                {
                    var permissions = await _permissionService.GetUserPermissionsAsync(userId, userTypeId);
                    
                    // Get user types for role mapping
                    var userTypes = await _permissionService.GetUserTypesAsync();
                    var currentUserType = userTypes.FirstOrDefault(ut => ut.Id == userTypeId);

                    return Ok(new
                    {
                        userId = userId,
                        userTypeId = userTypeId,
                        userTypeName = currentUserType?.TypeName ?? "Unknown",
                        permissions = permissions.PagePermissions,
                        userTypes = userTypes.Where(ut => ut.IsActive).Select(ut => new
                        {
                            id = ut.Id,
                            name = ut.TypeName
                        }).ToList()
                    });
                }

                return BadRequest(new { message = "Invalid session data" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user permissions");
                return StatusCode(500, new { message = "Failed to get permissions" });
            }
        }

        [HttpGet("permissions/page/{pageId}")]
        public async Task<IActionResult> GetPagePermissions(int pageId)
        {
            try
            {
                var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated") == "true";
                if (!isAuthenticated)
                {
                    return Unauthorized(new { message = "Not authenticated" });
                }

                var userTypeIdStr = HttpContext.Session.GetString("UserRole");
                if (int.TryParse(userTypeIdStr, out var userTypeId))
                {
                    var permissions = await _permissionService.GetPagePermissionsAsync(pageId, userTypeId);
                    return Ok(permissions);
                }

                return BadRequest(new { message = "Invalid session data" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting page permissions for pageId: {PageId}", pageId);
                return StatusCode(500, new { message = "Failed to get page permissions" });
            }
        }

        [HttpGet("user-info")]
        public async Task<IActionResult> GetUserInfo()
        {
            try
            {
                var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated") == "true";
                if (!isAuthenticated)
                {
                    return Unauthorized(new { message = "Not authenticated" });
                }

                var userName = HttpContext.Session.GetString("EmployeeName");
                var userTypeIdStr = HttpContext.Session.GetString("UserRole");
                var userTypeName = HttpContext.Session.GetString("UserTypeName");

                // If no user type name in session, get it from the service
                if (string.IsNullOrEmpty(userTypeName) && int.TryParse(userTypeIdStr, out var userTypeId))
                {
                    var userTypes = await _permissionService.GetUserTypesAsync();
                    var currentUserType = userTypes.FirstOrDefault(ut => ut.Id == userTypeId);
                    userTypeName = currentUserType?.TypeName;
                }

                return Ok(new
                {
                    userName = userName ?? "Unknown",
                    userTypeId = userTypeIdStr ?? "0",
                    userTypeName = userTypeName ?? "Unknown"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user info");
                return StatusCode(500, new { message = "Failed to get user info" });
            }
        }

        // NEW: Proxy permission check through PermissionService (used by permission-manager.js)
        [HttpGet("check-permission")]
        public async Task<IActionResult> CheckPermission([FromQuery] int? userId, [FromQuery] int? userTypeId, [FromQuery] int pageId, [FromQuery] string permissionType)
        {
            try
            {
                if (pageId <= 0 || string.IsNullOrWhiteSpace(permissionType))
                {
                    return BadRequest(new { message = "pageId and permissionType are required" });
                }

                // Fallback to session values if not provided
                if (!userId.HasValue)
                {
                    var userIdStr = HttpContext.Session.GetString("UserID") ?? HttpContext.Session.GetString("UserId");
                    if (int.TryParse(userIdStr, out var uid)) userId = uid;
                }
                if (!userTypeId.HasValue)
                {
                    var userTypeIdStr = HttpContext.Session.GetString("UserRole");
                    if (int.TryParse(userTypeIdStr, out var utid)) userTypeId = utid;
                }

                var hasPermission = await _permissionService.HasPermissionAsync(userId, userTypeId, pageId, permissionType);
                return Ok(hasPermission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking permission via SessionController: UserId={UserId}, UserTypeId={UserTypeId}, PageId={PageId}, PermissionType={PermissionType}", userId, userTypeId, pageId, permissionType);
                return StatusCode(500, new { message = "Failed to check permission" });
            }
        }
    }
}