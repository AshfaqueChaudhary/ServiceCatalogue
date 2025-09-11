using ServiceCatalogue.Business.Dtos.UserDtos;
using ServiceCatalogue.Business.Services.UserServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> GetAll()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve users", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserReadDto>> GetById(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user", error = ex.Message });
            }
        }

        [HttpGet("username/{username}")]
        public async Task<ActionResult<UserReadDto>> GetByUsername(string username)
        {
            try
            {
                var user = await _userService.GetUserByUserNameAsync(username);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user", error = ex.Message });
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            try
            {
                var count = await _userService.GetUsersCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get users count", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserReadDto>> Create(UserCreateDto userDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdUser = await _userService.CreateUserAsync(userDto);
                return CreatedAtAction(nameof(GetById), new { id = createdUser.UserID }, createdUser);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create user", error = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(UserUpdateDto userDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _userService.UpdateUserAsync(userDto);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (ArgumentException)
            {
                return NotFound(new { message = "User not found" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update user", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _userService.DeleteUserAsync(id);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete user", error = ex.Message });
            }
        }

        [HttpPost("{id}/change-password")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordRequest request)
        {
            try
            {
                var result = await _userService.ChangePasswordAsync(id, request.NewPassword, request.UpdatedBy);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to change password", error = ex.Message });
            }
        }

        [HttpPost("{id}/update-token-expiry")]
        public async Task<IActionResult> UpdateTokenExpiry(int id, [FromBody] UpdateTokenExpiryRequest request)
        {
            try
            {
                var result = await _userService.UpdateTokenExpiryAsync(id, request.TokenExpiryMinutes, request.UpdatedBy);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update token expiry", error = ex.Message });
            }
        }

        [HttpGet("exists/{username}")]
        public async Task<ActionResult<bool>> UserExists(string username, [FromQuery] int? excludeUserId = null)
        {
            try
            {
                var exists = await _userService.UserExistsAsync(username, excludeUserId);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to check user existence", error = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> SearchUsers(
            [FromQuery] string? userName = null,
            [FromQuery] string? employeeName = null,
            [FromQuery] int? typeID = null,
            [FromQuery] int? tokenExpiryMinutes = null,
            [FromQuery] bool? useActiveDirectoryAuth = null,
            [FromQuery] bool? valid = null)
        {
            try
            {
                var searchCriteria = new ServiceCatalogue.Shared.Search.UserSearchCriteriaDto
                {
                    UserName = userName,
                    EmployeeName = employeeName,
                    TypeID = typeID,
                    TokenExpiryMinutes = tokenExpiryMinutes,
                    UseActiveDirectoryAuth = useActiveDirectoryAuth,
                    Valid = valid
                };

                var users = await _userService.SearchUsersAsync(searchCriteria);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to search users", error = ex.Message });
            }
        }
    }

    // Request models for specific operations

    public class ChangePasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
        public int UpdatedBy { get; set; }
    }

    public class UpdateTokenExpiryRequest
    {
        public int TokenExpiryMinutes { get; set; }
        public int UpdatedBy { get; set; }
    }
}