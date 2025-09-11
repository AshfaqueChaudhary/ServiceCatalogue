using ServiceCatalogue.Business.Dtos.UserPagePermissionDtos;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.UserPagePermissionRepo;
using ServiceCatalogue.Shared.Response;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services.UserPagePermissionServices
{
    public class UserPagePermissionService : IUserPagePermissionService
    {
        private readonly IUserPagePermissionRepository _repository;
        private readonly ILogger<UserPagePermissionService> _logger;

        public UserPagePermissionService(IUserPagePermissionRepository repository, ILogger<UserPagePermissionService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<UserPagePermissionReadDto>> GetAllPermissionsAsync()
        {
            try
            {
                var permissions = await _repository.GetAllPermissionsAsync();
                return permissions.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all permissions");
                throw;
            }
        }

        public async Task<UserPagePermissionReadDto?> GetPermissionByIdAsync(int id)
        {
            try
            {
                var permission = await _repository.GetPermissionByIdAsync(id);
                return permission != null ? MapToReadDto(permission) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting permission by id {PermissionId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<UserPagePermissionReadDto>> GetPermissionsByUserTypeAsync(int userTypeId)
        {
            try
            {
                var permissions = await _repository.GetPermissionsByUserTypeAsync(userTypeId);
                return permissions.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting permissions for user type {UserTypeId}", userTypeId);
                throw;
            }
        }

        public async Task<IEnumerable<UserPagePermissionReadDto>> GetPermissionsByPageAsync(int pageId)
        {
            try
            {
                var permissions = await _repository.GetPermissionsByPageAsync(pageId);
                return permissions.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting permissions for page {PageId}", pageId);
                throw;
            }
        }

        public async Task<IEnumerable<UserPagePermissionReadDto>> GetPermissionsByUserAsync(int userId)
        {
            try
            {
                var permissions = await _repository.GetPermissionsByUserAsync(userId);
                return permissions.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting permissions for user {UserId}", userId);
                throw;
            }
        }

        public async Task<UserPagePermissionReadDto> CreatePermissionAsync(UserPagePermissionCreateDto permissionDto)
        {
            try
            {
                // Validate business rules
                if (permissionDto.UserId == null && permissionDto.UserTypeId == null)
                {
                    throw new InvalidOperationException("Either UserId or UserTypeId must be specified");
                }

                if (permissionDto.UserId != null && permissionDto.UserTypeId != null)
                {
                    throw new InvalidOperationException("Cannot specify both UserId and UserTypeId");
                }

                // Check if permission already exists
                if (await _repository.PermissionExistsAsync(permissionDto.UserId, permissionDto.UserTypeId, permissionDto.PageId))
                {
                    throw new InvalidOperationException("Permission already exists for this user/usertype and page combination");
                }

                var permission = MapToEntity(permissionDto);
                permission.CreatedDate = DateTime.UtcNow;

                var createdPermission = await _repository.CreatePermissionAsync(permission);
                return MapToReadDto(createdPermission);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating permission");
                throw;
            }
        }

        public async Task<Results> UpdatePermissionAsync(UserPagePermissionUpdateDto permissionDto)
        {
            try
            {
                var existingPermission = await _repository.GetPermissionByIdAsync(permissionDto.Id);
                if (existingPermission == null)
                {
                    return Results.Fail($"Permission with ID {permissionDto.Id} not found.");
                }

                // Update permission properties
                existingPermission.UserId = permissionDto.UserId;
                existingPermission.UserTypeId = permissionDto.UserTypeId;
                existingPermission.PageId = permissionDto.PageId;
                existingPermission.CanView = permissionDto.CanView;
                existingPermission.CanCreate = permissionDto.CanCreate;
                existingPermission.CanEdit = permissionDto.CanEdit;
                existingPermission.CanDelete = permissionDto.CanDelete;
                existingPermission.IsActive = permissionDto.IsActive;
                existingPermission.LastUpdatedDate = DateTime.UtcNow;
                existingPermission.LastUpdatedBy = permissionDto.LastUpdatedBy;

                await _repository.UpdatePermissionAsync(existingPermission);
                return Results.Ok("Permission updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating permission {PermissionId}", permissionDto.Id);
                return Results.Fail($"Error updating permission: {ex.Message}");
            }
        }

        public async Task<Results> DeletePermissionAsync(int id)
        {
            try
            {
                var permission = await _repository.GetPermissionByIdAsync(id);
                if (permission == null)
                {
                    return Results.Fail($"Permission with ID {id} not found.");
                }

                await _repository.DeletePermissionAsync(id);
                return Results.Ok("Permission deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting permission {PermissionId}", id);
                return Results.Fail($"Error deleting permission: {ex.Message}");
            }
        }

        public async Task<Results> BulkUpdateUserTypePermissionsAsync(int userTypeId, List<UserPagePermissionCreateDto> permissions)
        {
            try
            {
                // Prevent updating Super Admin permissions
                if (userTypeId == 1)
                {
                    return Results.Fail("Super Admin permissions cannot be modified. They have inherent access to all pages.");
                }

                // Filter out any Super Admin permissions from the list
                var configurablePermissions = permissions.Where(p => p.UserTypeId != 1).ToList();

                // Delete existing permissions for this user type
                await _repository.DeletePermissionsByUserTypeAsync(userTypeId);

                // Create new permissions
                foreach (var permissionDto in configurablePermissions)
                {
                    permissionDto.UserTypeId = userTypeId;
                    permissionDto.UserId = null; // Ensure UserId is null for user type permissions

                    var permission = MapToEntity(permissionDto);
                    permission.CreatedDate = DateTime.UtcNow;

                    await _repository.CreatePermissionAsync(permission);
                }

                return Results.Ok($"Permissions updated successfully for user type {userTypeId}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while bulk updating permissions for user type {UserTypeId}", userTypeId);
                return Results.Fail($"Error updating permissions: {ex.Message}");
            }
        }

        public async Task<Results> SetUserTypePagePermissionsAsync(int userTypeId, List<UserPagePermissionCreateDto> permissions)
        {
            return await BulkUpdateUserTypePermissionsAsync(userTypeId, permissions);
        }

        public async Task<bool> HasPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType)
        {
            //try
            //{
            //    return await _repository.HasPermissionAsync(userId, userTypeId, pageId, permissionType);
            //}
            // Super Admin (userTypeId = 1) always has all permissions
            try
            {
                if (userTypeId == 1)
                {
                    _logger.LogInformation("Super Admin (UserTypeId: 1) granted automatic {PermissionType} permission for PageId: {PageId}",
                        permissionType, pageId);
                    return true;
                }

                return await _repository.HasPermissionAsync(userId, userTypeId, pageId, permissionType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking permission");
                return false; // Default to no permission on error
            }
        }

        public async Task<int> GetPermissionsCountAsync()
        {
            try
            {
                return await _repository.GetPermissionsCountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting permissions count");
                throw;
            }
        }

        #region Private Mapping Methods

        private static UserPagePermissionReadDto MapToReadDto(UserPagePermission permission)
        {
            return new UserPagePermissionReadDto
            {
                Id = permission.Id,
                UserId = permission.UserId,
                UserName = permission.User?.UserName ?? string.Empty,
                UserTypeId = permission.UserTypeId,
                UserTypeName = permission.UserType?.TypeName ?? string.Empty,
                PageId = permission.PageId,
                PageName = permission.Page?.PageName ?? string.Empty,
                Controller = permission.Page?.Controller ?? string.Empty,
                Action = permission.Page?.Action ?? string.Empty,
                CanView = permission.CanView,
                CanCreate = permission.CanCreate,
                CanEdit = permission.CanEdit,
                CanDelete = permission.CanDelete,
                IsActive = permission.IsActive,
                CreatedDate = permission.CreatedDate,
                CreatedBy = permission.CreatedBy,
                LastUpdatedDate = permission.LastUpdatedDate,
                LastUpdatedBy = permission.LastUpdatedBy
            };
        }

        private static UserPagePermission MapToEntity(UserPagePermissionCreateDto dto)
        {
            return new UserPagePermission
            {
                UserId = dto.UserId,
                UserTypeId = dto.UserTypeId,
                PageId = dto.PageId,
                CanView = dto.CanView,
                CanCreate = dto.CanCreate,
                CanEdit = dto.CanEdit,
                CanDelete = dto.CanDelete,
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy
            };
        }

        #endregion
    }
}