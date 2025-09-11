using ServiceCatalogue.Business.Dtos.UserDtos;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.UserRepo;
using ServiceCatalogue.Shared.Response;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetAllUsersAsync();
                return users.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all users");
                throw;
            }
        }

        public async Task<UserReadDto?> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetUserByIdAsync(id);
                return user != null ? MapToReadDto(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user by id {UserId}", id);
                throw;
            }
        }

        public async Task<UserReadDto?> GetUserByUserNameAsync(string userName)
        {
            try
            {
                var user = await _userRepository.GetUserByUserNameAsync(userName);
                return user != null ? MapToReadDto(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user by username {UserName}", userName);
                throw;
            }
        }

        public async Task<UserReadDto> CreateUserAsync(UserCreateDto userDto)
        {
            try
            {
                // Check if user already exists
                if (await _userRepository.UserExistsAsync(userDto.UserName))
                {
                    throw new InvalidOperationException($"User with username '{userDto.UserName}' already exists.");
                }

                var user = MapToEntity(userDto);
                user.CreatedDate = DateTime.UtcNow;
                user.CreatedBy = userDto.CreatedBy.ToString();

                var createdUser = await _userRepository.CreateUserAsync(user);
                return MapToReadDto(createdUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user {UserName}", userDto.UserName);
                throw;
            }
        }

        public async Task<Results> UpdateUserAsync(UserUpdateDto userDto)
        {
            try
            {
                var existingUser = await _userRepository.GetUserByIdAsync(userDto.UserID);
                if (existingUser == null)
                {
                    return Results.Fail($"User with ID {userDto.UserID} not found.");
                }

                // Check if username is taken by another user
                if (await _userRepository.UserExistsAsync(userDto.UserName, userDto.UserID))
                {
                    return Results.Fail($"Username '{userDto.UserName}' is already taken by another user.");
                }

                // Update user properties
                existingUser.UserName = userDto.UserName;
                existingUser.EmployeeName = userDto.EmployeeName;
                existingUser.TypeID = userDto.TypeID;
                existingUser.Valid = userDto.Valid;
                existingUser.UseActiveDirectoryAuth = userDto.UseActiveDirectoryAuth;
                existingUser.TokenExpiryMinutes = userDto.TokenExpiryMinutes;
                existingUser.LastUpdatedDate = DateTime.UtcNow;
                existingUser.LastUpdatedBy = userDto.LastUpdatedBy?.ToString();

                // Update password if provided
                if (!string.IsNullOrEmpty(userDto.Password))
                {
                    existingUser.Password = userDto.Password; // In real app, hash this
                }

                await _userRepository.UpdateUserAsync(existingUser);
                return Results.Ok("User updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user {UserId}", userDto.UserID);
                return Results.Fail($"Error updating user: {ex.Message}");
            }
        }

        public async Task<Results> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetUserByIdAsync(id);
                if (user == null)
                {
                    return Results.Fail($"User with ID {id} not found.");
                }

                await _userRepository.DeleteUserAsync(id);
                return Results.Ok("User deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user {UserId}", id);
                return Results.Fail($"Error deleting user: {ex.Message}");
            }
        }

        public async Task<IEnumerable<UserReadDto>> SearchUsersAsync(Shared.Search.UserSearchCriteriaDto criteria)
        {
            try
            {
                // Implementation would depend on your specific search repository method
                var users = await _userRepository.GetAllUsersAsync();

                // Apply filters based on criteria
                var filteredUsers = users.AsQueryable();

                if (!string.IsNullOrEmpty(criteria.UserName))
                {
                    filteredUsers = filteredUsers.Where(u => u.UserName != null && u.UserName.Contains(criteria.UserName, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrEmpty(criteria.EmployeeName))
                {
                    filteredUsers = filteredUsers.Where(u => u.EmployeeName != null && u.EmployeeName.Contains(criteria.EmployeeName, StringComparison.OrdinalIgnoreCase));
                }

                if (criteria.TypeID.HasValue)
                {
                    filteredUsers = filteredUsers.Where(u => u.TypeID == criteria.TypeID.Value);
                }

                if (criteria.TokenExpiryMinutes.HasValue)
                {
                    filteredUsers = filteredUsers.Where(u => u.TokenExpiryMinutes == criteria.TokenExpiryMinutes.Value);
                }

                if (criteria.UseActiveDirectoryAuth.HasValue)
                {
                    filteredUsers = filteredUsers.Where(u => u.UseActiveDirectoryAuth == criteria.UseActiveDirectoryAuth.Value);
                }

                if (criteria.Valid.HasValue)
                {
                    filteredUsers = filteredUsers.Where(u => u.Valid == criteria.Valid.Value);
                }

                return filteredUsers.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching users");
                throw;
            }
        }

        public async Task<int> GetUsersCountAsync()
        {
            try
            {
                return await _userRepository.GetUsersCountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting users count");
                throw;
            }
        }

        public async Task<bool> UserExistsAsync(string userName, int? excludeUserId = null)
        {
            try
            {
                return await _userRepository.UserExistsAsync(userName, excludeUserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking if user exists {UserName}", userName);
                throw;
            }
        }

        public async Task<Results> ChangePasswordAsync(int userId, string newPassword, int updatedBy)
        {
            try
            {
                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return Results.Fail($"User with ID {userId} not found.");
                }

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    return Results.Fail("Password cannot be empty.");
                }

                user.Password = newPassword; // In real app, hash this
                user.LastUpdatedDate = DateTime.UtcNow;
                user.LastUpdatedBy = updatedBy.ToString();

                await _userRepository.UpdateUserAsync(user);
                return Results.Ok("Password changed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while changing password for user {UserId}", userId);
                return Results.Fail($"Error changing password: {ex.Message}");
            }
        }

        public async Task<Results> UpdateTokenExpiryAsync(int userId, int tokenExpiryMinutes, int updatedBy)
        {
            try
            {
                if (tokenExpiryMinutes < 15 || tokenExpiryMinutes > 1440)
                {
                    return Results.Fail("Token expiry must be between 15 minutes and 24 hours (1440 minutes).");
                }

                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return Results.Fail($"User with ID {userId} not found.");
                }

                user.TokenExpiryMinutes = tokenExpiryMinutes;
                user.LastUpdatedDate = DateTime.UtcNow;
                user.LastUpdatedBy = updatedBy.ToString();

                await _userRepository.UpdateUserAsync(user);
                return Results.Ok("Token expiry updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating token expiry for user {UserId}", userId);
                return Results.Fail($"Error updating token expiry: {ex.Message}");
            }
        }

        #region Private Mapping Methods

        private static UserReadDto MapToReadDto(User user)
        {
            return new UserReadDto
            {
                UserID = user.UserID,
                UserName = user.UserName ?? string.Empty,
                EmployeeName = user.EmployeeName ?? string.Empty,
                TypeID = user.TypeID ?? 0,
                UserTypeName = user.UserType?.TypeName ?? string.Empty,
                Valid = user.Valid ?? true,
                UseActiveDirectoryAuth = user.UseActiveDirectoryAuth,
                TokenExpiryMinutes = user.TokenExpiryMinutes,
                CreatedDate = user.CreatedDate,
                CreatedBy = user.CreatedBy,
                LastUpdatedDate = user.LastUpdatedDate,
                LastUpdatedBy = user.LastUpdatedBy
            };
        }

        private static User MapToEntity(UserCreateDto dto)
        {
            return new User
            {
                UserName = dto.UserName,
                Password = dto.Password, // In real app, hash this
                EmployeeName = dto.EmployeeName,
                TypeID = dto.TypeID,
                Valid = dto.Valid,
                UseActiveDirectoryAuth = dto.UseActiveDirectoryAuth,
                TokenExpiryMinutes = dto.TokenExpiryMinutes
            };
        }

        #endregion
    }
}