using ServiceCatalogue.Web.Models.Dtos.Auth;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly Services.AuthService _authService;

        public AuthController(Services.AuthService authServices)
        {
            _authService = authServices;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (_authService.IsAuthenticated())
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var (success, message) = await _authService.Login(model);

                if (success)
                {
                    // Set session start time for session management
                    HttpContext.Session.SetString("SessionStartTime", DateTime.UtcNow.ToString());
                    
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", message);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error:Try with correct Username and Password");
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            _authService.Logout();
            return RedirectToAction("Login");
        }

        // Unauthorized access page - for users who try to access restricted pages
        [HttpGet]
        public IActionResult Unauthorized()
        {
            // Check if user is authenticated
            if (!_authService.IsAuthenticated())
            {
                return RedirectToAction("Login");
            }

            // Get user info for display on unauthorized page
            ViewBag.UserName = _authService.GetCurrentUserName();
            ViewBag.UserRole = _authService.GetCurrentUserRole();
            
            // Get additional session info
            ViewBag.UserId = HttpContext.Session.GetString("UserID");
            ViewBag.UserTypeName = HttpContext.Session.GetString("UserTypeName") ?? $"User Type {ViewBag.UserRole}";
            ViewBag.AuthSource = HttpContext.Session.GetString("AuthSource");
            
            // Log unauthorized access attempt
            var logInfo = new
            {
                UserId = ViewBag.UserId,
                UserName = ViewBag.UserName,
                UserRole = ViewBag.UserRole,
                RequestedUrl = Request.Headers["Referer"].ToString(),
                Timestamp = DateTime.UtcNow,
                UserAgent = Request.Headers["User-Agent"].ToString(),
                IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };
            
            Console.WriteLine($"UNAUTHORIZED ACCESS ATTEMPT: {System.Text.Json.JsonSerializer.Serialize(logInfo)}");
            
            return View();
        }

        // Session Management Methods
        [HttpGet]
        public IActionResult GetTokenTimeRemaining()
        {
            try
            {
                if (!_authService.IsAuthenticated())
                {
                    return Json(new { timeRemaining = 0 });
                }

                var tokenTimeRemaining = _authService.GetTokenTimeRemaining();
                if (tokenTimeRemaining.HasValue)
                {
                    return Json(new { timeRemaining = (int)tokenTimeRemaining.Value.TotalSeconds });
                }

                return Json(new { timeRemaining = 0 });
            }
            catch (Exception)
            {
                return Json(new { timeRemaining = 0 });
            }
        }

        [HttpPost]
        public IActionResult ExtendSession()
        {
            try
            {
                if (!_authService.IsAuthenticated())
                {
                    return Json(new { success = false, message = "Not authenticated" });
                }

                // For JWT-based auth, we can't really extend the token from client side
                // But we can update the session activity time
                HttpContext.Session.SetString("LastActivity", DateTime.UtcNow.ToString());
                
                return Json(new { success = true, message = "Session activity updated" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Failed to extend session" });
            }
        }
    }
}
