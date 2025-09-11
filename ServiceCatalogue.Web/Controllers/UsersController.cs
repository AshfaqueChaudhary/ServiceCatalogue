using ServiceCatalogue.Business.Dtos.UserDtos;
using ServiceCatalogue.Web.Models.Dtos.User;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly UsersService _usersService;
        private readonly UserTypesService _userTypesService;

        public UsersController(UsersService usersService, UserTypesService userTypesService)
        {
            _usersService = usersService;
            _userTypesService = userTypesService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Get all user types for dropdown
                var userTypes = await _userTypesService.GetAllUserTypesAsync();

                var viewModel = new UserVM
                {
                    UserTypeOptions = userTypes.Select(ut => new SelectListItem
                    {
                        Value = ut.Id.ToString(),
                        Text = ut.TypeName
                    })
                };
                return View(viewModel);
            }
            catch (Exception)
            {
                return View(null);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _usersService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserCount()
        {
            var count = await _usersService.GetUsersCountAsync();
            return Ok(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _usersService.GetUserByIdAsync(id);
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userData)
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
                userData.CreatedBy = userId.ToString();
                var result = await _usersService.CreateUserAsync(userData);
                return Ok(new { isSuccess = true, message = "User created successfully", data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser([FromBody] UserUpdateDto userData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var userName = HttpContext.Session.GetString("UserName");
                if (!string.IsNullOrEmpty(userName) && int.TryParse(userName, out int userId))
                {
                    userData.LastUpdatedBy = userId.ToString();
                }
                await _usersService.UpdateUserAsync(userData);
                return Ok(new { isSuccess = true, message = "User updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                await _usersService.DeleteUserAsync(id);
                return Ok(new { isSuccess = true, message = "User deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchUsers(
            string userName = null,
            string employeeName = null,
            int? typeID = null,
            int? tokenExpiryMinutes = null,
            bool? useActiveDirectoryAuth = null,
            bool? valid = null)
        {
            try
            {
                var users = await _usersService.SearchUsersAsync(
                    userName,
                    employeeName,
                    typeID,
                    tokenExpiryMinutes,
                    useActiveDirectoryAuth,
                    valid);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}