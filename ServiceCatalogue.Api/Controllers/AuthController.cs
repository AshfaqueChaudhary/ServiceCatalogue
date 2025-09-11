using ServiceCatalogue.Business.Dtos.LoginDtos;
using ServiceCatalogue.Business.Services.IAuthServices;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var authModel = await _authService.LoginAsync(loginDto);

            if (!authModel.IsAuthenticated)
                return Unauthorized(new { Message = authModel.Message });

            return Ok(authModel);
        }
    }
}
