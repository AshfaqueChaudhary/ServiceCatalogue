using ServiceCatalogue.Business.Dtos.UserTypeDtos;
using ServiceCatalogue.Business.Services.UserTypeServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserTypesController : ControllerBase
    {
        private readonly IUserTypeService _userTypeService;

        public UserTypesController(IUserTypeService userTypeService)
        {
            _userTypeService = userTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserTypeReadDto>>> GetAll()
        {
            try
            {
                var userTypes = await _userTypeService.GetAllUserTypesAsync();
                return Ok(userTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user types", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserTypeReadDto>> GetById(int id)
        {
            try
            {
                var userType = await _userTypeService.GetUserTypeByIdAsync(id);
                if (userType == null)
                    return NotFound(new { message = "User type not found" });

                return Ok(userType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to retrieve user type", error = ex.Message });
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            try
            {
                var count = await _userTypeService.GetUserTypesCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get user types count", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<UserTypeReadDto>> Create(UserTypeCreateDto userTypeDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdUserType = await _userTypeService.CreateUserTypeAsync(userTypeDto);
                return CreatedAtAction(nameof(GetById), new { id = createdUserType.Id }, createdUserType);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to create user type", error = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update(UserTypeUpdateDto userTypeDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _userTypeService.UpdateUserTypeAsync(userTypeDto);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (ArgumentException)
            {
                return NotFound(new { message = "User type not found" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update user type", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _userTypeService.DeleteUserTypeAsync(id);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete user type", error = ex.Message });
            }
        }

        [HttpGet("dropdown")]
        public async Task<ActionResult> GetForDropdown()
        {
            try
            {
                var userTypes = await _userTypeService.GetAllUserTypesAsync();
                var dropdownData = userTypes.Select(ut => new
                {
                    Value = ut.Id,
                    Text = ut.TypeName
                });
                return Ok(dropdownData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get user types for dropdown", error = ex.Message });
            }
        }

        [HttpGet("{userTypeId}/permissions")]
        public async Task<ActionResult> GetUserTypePermissions(int userTypeId)
        {
            try
            {
                var permissions = await _userTypeService.GetUserTypePermissionsAsync(userTypeId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get user type permissions", error = ex.Message });
            }
        }

        [HttpPost("{userTypeId}/permissions")]
        public async Task<ActionResult> SetUserTypePermissions(int userTypeId, [FromBody] List<UserPagePermissionDto> permissions)
        {
            try
            {
                var result = await _userTypeService.SetUserTypePermissionsAsync(userTypeId, permissions);
                if (result.IsSuccess)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to set user type permissions", error = ex.Message });
            }
        }
    }
}