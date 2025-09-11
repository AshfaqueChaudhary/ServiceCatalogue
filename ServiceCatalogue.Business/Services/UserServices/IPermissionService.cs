using ServiceCatalogue.Business.Dtos.UserPagePermissionDtos;

namespace ServiceCatalogue.Business.Services.UserServices
{
    public interface IPermissionService
    {
        Task<bool> CanUserViewPageAsync(int userId, string controller, string action);
        Task<bool> CanUserCreateAsync(int userId, string controller, string action);
        Task<bool> CanUserEditAsync(int userId, string controller, string action);
        Task<bool> CanUserDeleteAsync(int userId, string controller, string action);
        Task<List<UserPagePermissionReadDto>> GetUserPermissionsAsync(int userId);
        Task<List<string>> GetUserAccessiblePagesAsync(int userId);
    }
}