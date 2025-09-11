using ServiceCatalogue.Business.Dtos.UserTypeDtos;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.UserPagePermissionRepo;
using ServiceCatalogue.DataAccess.Repository.UserTypeRepo;
using ServiceCatalogue.Shared.Response;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services.UserTypeServices
{
    public class UserTypeService : IUserTypeService
    {
        private readonly IUserTypeRepository _userTypeRepository;
        private readonly IUserPagePermissionRepository _userPagePermissionRepository;
        private readonly ILogger<UserTypeService> _logger;

        public UserTypeService(IUserTypeRepository userTypeRepository, ILogger<UserTypeService> logger, IUserPagePermissionRepository userPagePermissionRepository)
        {
            _userTypeRepository = userTypeRepository;
            _logger = logger;
            _userPagePermissionRepository = userPagePermissionRepository;
        }

        public async Task<IEnumerable<UserTypeReadDto>> GetAllUserTypesAsync()
        {
            try
            {
                var userTypes = await _userTypeRepository.GetAllAsync();
                return userTypes.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all user types");
                throw;
            }
        }

        public async Task<UserTypeReadDto?> GetUserTypeByIdAsync(int id)
        {
            try
            {
                var userType = await _userTypeRepository.GetByIdAsync(id);
                return userType != null ? MapToReadDto(userType) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user type by id {UserTypeId}", id);
                throw;
            }
        }

        public async Task<UserTypeReadDto> CreateUserTypeAsync(UserTypeCreateDto userTypeDto)
        {
            try
            {
                // Check if user type already exists
                if (await _userTypeRepository.ExistsAsync(userTypeDto.TypeName))
                {
                    throw new InvalidOperationException($"User type with name '{userTypeDto.TypeName}' already exists.");
                }

                var userType = MapToEntity(userTypeDto);
                userType.CreatedDate = DateTime.UtcNow;
                userType.CreatedBy = userTypeDto.CreatedBy.ToString();

                var createdUserType = await _userTypeRepository.AddAsync(userType);
                return MapToReadDto(createdUserType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user type {TypeName}", userTypeDto.TypeName);
                throw;
            }
        }

        public async Task<Results> UpdateUserTypeAsync(UserTypeUpdateDto userTypeDto)
        {
            try
            {
                var existingUserType = await _userTypeRepository.GetByIdAsync(userTypeDto.Id);
                if (existingUserType == null)
                {
                    return Results.Fail($"User type with ID {userTypeDto.Id} not found.");
                }

                // Check if type name is taken by another user type
                if (await _userTypeRepository.ExistsAsync(userTypeDto.TypeName, userTypeDto.Id))
                {
                    return Results.Fail($"User type name '{userTypeDto.TypeName}' is already taken by another user type.");
                }

                // Update user type properties
                existingUserType.TypeName = userTypeDto.TypeName;
                existingUserType.Description = userTypeDto.Description;
                existingUserType.IsActive = userTypeDto.IsActive;
                existingUserType.LastUpdatedDate = DateTime.UtcNow;
                existingUserType.LastUpdatedBy = userTypeDto.LastUpdatedBy?.ToString();

                await _userTypeRepository.UpdateAsync(existingUserType);
                return Results.Ok("User type updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user type {UserTypeId}", userTypeDto.Id);
                return Results.Fail($"Error updating user type: {ex.Message}");
            }
        }

        public async Task<Results> DeleteUserTypeAsync(int id)
        {
            try
            {
                var result = await _userTypeRepository.DeleteAsync(id);

                if (result.IsSuccess)
                {
                    return Results.Ok(result.Message);
                }
                else
                {
                    return Results.Fail(result.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user type {UserTypeId}", id);
                return Results.Fail($"Error deleting user type: {ex.Message}");
            }
        }

        public async Task<int> GetUserTypesCountAsync()
        {
            try
            {
                return await _userTypeRepository.GetCountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user types count");
                throw;
            }
        }

        public async Task<bool> ExistsAsync(string typeName, int? excludeId = null)
        {
            try
            {
                return await _userTypeRepository.ExistsAsync(typeName, excludeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking if user type exists {TypeName}", typeName);
                throw;
            }
        }

        public async Task<IEnumerable<UserPagePermissionDto>> GetUserTypePermissionsAsync(int userTypeId)
        {
            try
            {
                // This would need to be implemented based on your UserPagePermissions repository
                // For now, returning empty list as placeholder
                _logger.LogInformation("Getting permissions for user type {UserTypeId}", userTypeId);
                var permissions = await _userPagePermissionRepository.GetPermissionsByUserTypeAsync(userTypeId);

                return permissions.Select(p => new UserPagePermissionDto
                {
                    PageId = p.PageId,
                    PageName = p.Page?.PageName ?? "Unknown Page",
                    CanView = p.CanView,
                    CanCreate = p.CanCreate,
                    CanEdit = p.CanEdit,
                    CanDelete = p.CanDelete
                });
                //return new List<UserPagePermissionDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting user type permissions {UserTypeId}", userTypeId);
                throw;
            }
        }

        public async Task<Results> SetUserTypePermissionsAsync(int userTypeId, List<UserPagePermissionDto> permissions)
        {
            //try
            //{
            //    // Verify user type exists
            //    var userType = await _userTypeRepository.GetByIdAsync(userTypeId);
            //    if (userType == null)
            //    {
            //        return Results.Fail($"User type with ID {userTypeId} not found.");
            //    }

            //    // This would need to be implemented based on your UserPagePermissions repository
            //    // For now, returning success as placeholder
            //    _logger.LogInformation("Setting permissions for user type {UserTypeId}", userTypeId);

            //    return Results.Ok("User type permissions updated successfully.");
            //}
            try
            {
                // Verify user type exists
                var userType = await _userTypeRepository.GetByIdAsync(userTypeId);
                if (userType == null)
                {
                    return Results.Fail($"User type with ID {userTypeId} not found.");
                }

                _logger.LogInformation("Setting permissions for user type {UserTypeId}", userTypeId);

                // Delete existing permissions for this user type
                await _userPagePermissionRepository.DeletePermissionsByUserTypeAsync(userTypeId);

                // Create new permissions
                foreach (var permissionDto in permissions)
                {
                    var permission = new UserPagePermission
                    {
                        UserTypeId = userTypeId,
                        PageId = permissionDto.PageId,
                        CanView = permissionDto.CanView,
                        CanCreate = permissionDto.CanCreate,
                        CanEdit = permissionDto.CanEdit,
                        CanDelete = permissionDto.CanDelete,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow,
                        CreatedBy = "System" // You might want to pass this from the calling method
                    };

                    await _userPagePermissionRepository.CreatePermissionAsync(permission);
                }

                return Results.Ok("User type permissions updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while setting user type permissions {UserTypeId}", userTypeId);
                return Results.Fail($"Error setting user type permissions: {ex.Message}");
            }
        }

        #region Private Mapping Methods

        private static UserTypeReadDto MapToReadDto(UserType userType)
        {
            return new UserTypeReadDto
            {
                Id = userType.Id,
                TypeName = userType.TypeName,
                Description = userType.Description,
                IsActive = userType.IsActive,
                CreatedDate = userType.CreatedDate,
                CreatedBy = userType.CreatedBy,
                LastUpdatedDate = userType.LastUpdatedDate,
                LastUpdatedBy = userType.LastUpdatedBy
            };
        }

        private static UserType MapToEntity(UserTypeCreateDto dto)
        {
            return new UserType
            {
                TypeName = dto.TypeName,
                Description = dto.Description,
                IsActive = dto.IsActive
            };
        }

        #endregion
    }
}