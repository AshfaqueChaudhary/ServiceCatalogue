using ServiceCatalogue.Business.Dtos.UserPagePermissionDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.UserPagePermissionServices
{
    public interface IUserPagePermissionService
    {
        Task<IEnumerable<UserPagePermissionReadDto>> GetAllPermissionsAsync();
        Task<UserPagePermissionReadDto?> GetPermissionByIdAsync(int id);
        Task<IEnumerable<UserPagePermissionReadDto>> GetPermissionsByUserTypeAsync(int userTypeId);
        Task<IEnumerable<UserPagePermissionReadDto>> GetPermissionsByPageAsync(int pageId);
        Task<IEnumerable<UserPagePermissionReadDto>> GetPermissionsByUserAsync(int userId);
        Task<UserPagePermissionReadDto> CreatePermissionAsync(UserPagePermissionCreateDto permissionDto);
        Task<Results> UpdatePermissionAsync(UserPagePermissionUpdateDto permissionDto);
        Task<Results> DeletePermissionAsync(int id);
        Task<Results> BulkUpdateUserTypePermissionsAsync(int userTypeId, List<UserPagePermissionCreateDto> permissions);
        Task<Results> SetUserTypePagePermissionsAsync(int userTypeId, List<UserPagePermissionCreateDto> permissions);
        Task<bool> HasPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType);
        Task<int> GetPermissionsCountAsync();
    }
}