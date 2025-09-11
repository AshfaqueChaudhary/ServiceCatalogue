using ServiceCatalogue.Business.Services.IAuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetSessionStatus()
        {
            try
            {
                var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                if (string.IsNullOrEmpty(token))
                    return Unauthorized(new { Message = "No token provided" });

                var isValid = await _sessionService.IsSessionValidAsync(token);
                if (!isValid)
                    return Unauthorized(new { Message = "Session expired" });

                var remainingMinutes = await _sessionService.GetRemainingMinutesAsync(token);
                var shouldShowWarning = await _sessionService.ShouldShowWarningAsync(token);

                return Ok(new
                {
                    IsValid = isValid,
                    RemainingMinutes = remainingMinutes,
                    ShouldShowWarning = shouldShowWarning,
                    WarningMessage = shouldShowWarning ? await _sessionService.GenerateSessionWarningMessageAsync(token) : null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error checking session status", Error = ex.Message });
            }
        }

        [HttpPost("extend")]
        public async Task<IActionResult> ExtendSession()
        {
            try
            {
                var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                if (string.IsNullOrEmpty(token))
                    return Unauthorized(new { Message = "No token provided" });

                var success = await _sessionService.ExtendSessionAsync(token);
                if (!success)
                    return BadRequest(new { Message = "Failed to extend session" });

                return Ok(new { Message = "Session extended successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error extending session", Error = ex.Message });
            }
        }

        [HttpGet("expiry")]
        public async Task<IActionResult> GetSessionExpiry()
        {
            try
            {
                var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                if (string.IsNullOrEmpty(token))
                    return Unauthorized(new { Message = "No token provided" });

                var expiry = await _sessionService.GetSessionExpiryAsync(token);
                var remainingMinutes = await _sessionService.GetRemainingMinutesAsync(token);

                return Ok(new
                {
                    Expiry = expiry,
                    RemainingMinutes = remainingMinutes,
                    IsExpired = remainingMinutes <= 0
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error getting session expiry", Error = ex.Message });
            }
        }
    }
} 