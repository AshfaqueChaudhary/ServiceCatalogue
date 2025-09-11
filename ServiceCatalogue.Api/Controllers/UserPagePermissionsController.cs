using ServiceCatalogue.Business.Dtos.UserPagePermissionDtos;
using ServiceCatalogue.Business.Services.UserPagePermissionServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserPagePermissionsController : ControllerBase
    {
        private readonly IUserPagePermissionService _userPagePermissionService;

        public UserPagePermissionsController(IUserPagePermissionService userPagePermissionService)
        {
            _userPagePermissionService = userPagePermissionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserPagePermissionReadDto>>> GetAll()
        {
            try
            {
                var permissions = await _userPagePermissionService.GetAllPermissionsAsync();
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve permissions", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserPagePermissionReadDto>> GetById(int id)
        {
            try
            {
                var permission = await _userPagePermissionService.GetPermissionByIdAsync(id);
                if (permission == null)
                    return NotFound(new { message = "Permission not found" });

                return Ok(permission);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve permission", error = ex.Message });
            }
        }

        [HttpGet("user-type/{userTypeId}")]
        public async Task<ActionResult<IEnumerable<UserPagePermissionReadDto>>> GetByUserType(int userTypeId)
        {
            try
            {
                var permissions = await _userPagePermissionService.GetPermissionsByUserTypeAsync(userTypeId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user type permissions", error = ex.Message });
            }
        }

        [HttpGet("page/{pageId}")]
        public async Task<ActionResult<IEnumerable<UserPagePermissionReadDto>>> GetByPage(int pageId)
        {
            try
            {
                var permissions = await _userPagePermissionService.GetPermissionsByPageAsync(pageId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve page permissions", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<UserPagePermissionReadDto>>> GetByUser(int userId)
        {
            try
            {
                var permissions = await _userPagePermissionService.GetPermissionsByUserAsync(userId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user permissions", error = ex.Message });
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            try
            {
                var count = await _userPagePermissionService.GetPermissionsCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get permissions count", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserPagePermissionReadDto>> Create(UserPagePermissionCreateDto permissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdPermission = await _userPagePermissionService.CreatePermissionAsync(permissionDto);
                return CreatedAtAction(nameof(GetById), new { id = createdPermission.Id }, createdPermission);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create permission", error = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(UserPagePermissionUpdateDto permissionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _userPagePermissionService.UpdatePermissionAsync(permissionDto);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (ArgumentException)
            {
                return NotFound(new { message = "Permission not found" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update permission", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _userPagePermissionService.DeletePermissionAsync(id);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete permission", error = ex.Message });
            }
        }

        [HttpPost("user-type/{userTypeId}/bulk-update")]
        public async Task<IActionResult> BulkUpdateUserTypePermissions(int userTypeId, [FromBody] List<UserPagePermissionCreateDto> permissions)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _userPagePermissionService.BulkUpdateUserTypePermissionsAsync(userTypeId, permissions);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to bulk update permissions", error = ex.Message });
            }
        }

        [HttpPost("user-type/{userTypeId}/pages")]
        public async Task<IActionResult> SetUserTypePagePermissions(int userTypeId, [FromBody] List<UserPagePermissionCreateDto> permissions)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _userPagePermissionService.SetUserTypePagePermissionsAsync(userTypeId, permissions);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to set user type page permissions", error = ex.Message });
            }
        }

        [HttpGet("check-permission")]
        public async Task<ActionResult<bool>> CheckPermission([FromQuery] int? userId, [FromQuery] int? userTypeId, [FromQuery] int pageId, [FromQuery] string permissionType)
        {
            try
            {
                if (pageId <= 0 || string.IsNullOrEmpty(permissionType))
                    return BadRequest(new { message = "PageId and permissionType are required" });

                if (!userId.HasValue && !userTypeId.HasValue)
                    return BadRequest(new { message = "Either userId or userTypeId must be provided" });

                var hasPermission = await _userPagePermissionService.HasPermissionAsync(userId, userTypeId, pageId, permissionType);
                return Ok(hasPermission);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to check permission", error = ex.Message });
            }
        }

        [HttpDelete("user-type/{userTypeId}")]
        public async Task<IActionResult> DeleteByUserType(int userTypeId)
        {
            try
            {
                // This would be implemented if needed - bulk delete permissions for a user type
                var permissions = await _userPagePermissionService.GetPermissionsByUserTypeAsync(userTypeId);
                
                foreach (var permission in permissions)
                {
                    await _userPagePermissionService.DeletePermissionAsync(permission.Id);
                }

                return Ok(new { message = $"All permissions for user type {userTypeId} deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete user type permissions", error = ex.Message });
            }
        }

        [HttpDelete("user/{userId}")]
        public async Task<IActionResult> DeleteByUser(int userId)
        {
            try
            {
                // This would be implemented if needed - bulk delete permissions for a user
                var permissions = await _userPagePermissionService.GetPermissionsByUserAsync(userId);
                
                foreach (var permission in permissions)
                {
                    await _userPagePermissionService.DeletePermissionAsync(permission.Id);
                }

                return Ok(new { message = $"All permissions for user {userId} deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete user permissions", error = ex.Message });
            }
        }

        [HttpDelete("page/{pageId}")]
        public async Task<IActionResult> DeleteByPage(int pageId)
        {
            try
            {
                // This would be implemented if needed - bulk delete permissions for a page
                var permissions = await _userPagePermissionService.GetPermissionsByPageAsync(pageId);
                
                foreach (var permission in permissions)
                {
                    await _userPagePermissionService.DeletePermissionAsync(permission.Id);
                }

                return Ok(new { message = $"All permissions for page {pageId} deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete page permissions", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}/with-fallback")]
        public async Task<ActionResult<IEnumerable<UserPagePermissionReadDto>>> GetUserPermissionsWithFallback(int userId, [FromQuery] int? userTypeId)
        {
            try
            {
                var result = new List<UserPagePermissionReadDto>();
                
                // Get user-specific permissions first
                var userPermissions = await _userPagePermissionService.GetPermissionsByUserAsync(userId);
                var userPermissionsList = userPermissions.ToList();
                
                if (userTypeId.HasValue)
                {
                    // Get user-type permissions as fallback
                    var userTypePermissions = await _userPagePermissionService.GetPermissionsByUserTypeAsync(userTypeId.Value);
                    var userTypePermissionsList = userTypePermissions.ToList();
                    
                    // Start with user-type permissions as base
                    var allPermissions = new Dictionary<int, UserPagePermissionReadDto>();
                    
                    foreach (var permission in userTypePermissionsList)
                    {
                        allPermissions[permission.PageId] = permission;
                    }
                    
                    // Override with user-specific permissions
                    foreach (var permission in userPermissionsList)
                    {
                        allPermissions[permission.PageId] = permission;
                    }
                    
                    result = allPermissions.Values.ToList();
                }
                else
                {
                    // Only user permissions
                    result = userPermissionsList;
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user permissions with fallback", error = ex.Message });
            }
        }
    }
}