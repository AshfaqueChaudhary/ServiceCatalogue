using ServiceCatalogue.Business.Dtos.UserTypeDtos;
using ServiceCatalogue.Web.Models.Dtos.UserType;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Web.Controllers
{
    public class UserTypesController : Controller
    {
        private readonly UserTypesService _userTypesService;

        public UserTypesController(UserTypesService userTypesService)
        {
            _userTypesService = userTypesService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var viewModel = new UserTypeVM();
                return View(viewModel);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUserTypes()
        {
            var userTypes = await _userTypesService.GetAllUserTypesAsync();
            return Ok(userTypes);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserTypeCount()
        {
            var count = await _userTypesService.GetUserTypesCountAsync();
            return Ok(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserTypeById(int id)
        {
            var userType = await _userTypesService.GetUserTypeByIdAsync(id);
            return Ok(userType);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserType([FromBody] UserTypeCreateDto userTypeData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(userName))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }
                // Convert the user name to an integer
                if (!int.TryParse(userName, out int userId))
                {
                    return BadRequest(new { message = "Invalid user ID" });
                }
                userTypeData.CreatedBy = userId.ToString();
                var result = await _userTypesService.CreateUserTypeAsync(userTypeData);
                return Ok(new { isSuccess = true, message = "User type created successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUserType([FromBody] UserTypeUpdateDto userTypeData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (!string.IsNullOrEmpty(userName) && int.TryParse(userName, out int userId))
                {
                    userTypeData.LastUpdatedBy = userId.ToString();
                }

                await _userTypesService.UpdateUserTypeAsync(userTypeData);
                return Ok(new { isSuccess = true, message = "User type updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUserType(int id)
        {
            try
            {
                await _userTypesService.DeleteUserTypeAsync(id);
                return Ok(new { isSuccess = true, message = "User type deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchUserTypes(
            string typeName = null,
            string description = null,
            bool? isActive = null)
        {
            try
            {
                var userTypes = await _userTypesService.SearchUserTypesAsync(typeName, description, isActive);
                return Ok(userTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserTypesForDropdown()
        {
            try
            {
                var userTypes = await _userTypesService.GetAllUserTypesAsync();
                var dropdownItems = userTypes.Select(ut => new
                {
                    value = ut.Id.ToString(),
                    text = ut.TypeName
                });
                return Ok(dropdownItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserTypePermissions(int userTypeId)
        {
            try
            {
                var permissions = await _userTypesService.GetUserTypePermissionsAsync(userTypeId);
                return Ok(permissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to get user type permissions", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SetUserTypePermissions(int userTypeId, [FromBody] List<ServiceCatalogue.Web.Services.UserPagePermissionDto> permissions)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (permissions == null || !permissions.Any())
                {
                    return BadRequest(new { message = "No permissions provided" });
                }

                var result = await _userTypesService.SetUserTypePermissionsAsync(userTypeId, permissions);
                if (result.IsSuccess)
                {
                    return Ok(new { isSuccess = true, message = "User type permissions saved successfully" });
                }
                return BadRequest(new { isSuccess = false, message = result.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = "Failed to save user type permissions", error = ex.Message });
            }
        }
    }
}