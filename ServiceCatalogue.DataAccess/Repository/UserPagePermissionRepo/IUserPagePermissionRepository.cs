using ServiceCatalogue.DataAccess.Models;

namespace ServiceCatalogue.DataAccess.Repository.UserPagePermissionRepo
{
    public interface IUserPagePermissionRepository
    {
        Task<IEnumerable<UserPagePermission>> GetAllPermissionsAsync();
        Task<UserPagePermission?> GetPermissionByIdAsync(int id);
        Task<IEnumerable<UserPagePermission>> GetPermissionsByUserTypeAsync(int userTypeId);
        Task<IEnumerable<UserPagePermission>> GetPermissionsByPageAsync(int pageId);
        Task<IEnumerable<UserPagePermission>> GetPermissionsByUserAsync(int userId);
        Task<UserPagePermission> CreatePermissionAsync(UserPagePermission permission);
        Task UpdatePermissionAsync(UserPagePermission permission);
        Task DeletePermissionAsync(int id);
        Task DeletePermissionsByUserTypeAsync(int userTypeId);
        Task DeletePermissionsByUserAsync(int userId);
        Task<bool> PermissionExistsAsync(int? userId, int? userTypeId, int pageId);
        Task<bool> HasAccessPermissionAsync(int? userId, int? userTypeId, int pageId);
        Task<bool> HasUIPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType);
        Task<bool> HasPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType);
        Task<int> GetPermissionsCountAsync();
    }
}