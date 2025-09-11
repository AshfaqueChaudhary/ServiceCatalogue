using ServiceCatalogue.Business.Dtos.UserTypeDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.UserTypeServices
{
    public interface IUserTypeService
    {
        Task<IEnumerable<UserTypeReadDto>> GetAllUserTypesAsync();
        Task<UserTypeReadDto?> GetUserTypeByIdAsync(int id);
        Task<UserTypeReadDto> CreateUserTypeAsync(UserTypeCreateDto userTypeDto);
        Task<Results> UpdateUserTypeAsync(UserTypeUpdateDto userTypeDto);
        Task<Results> DeleteUserTypeAsync(int id);
        Task<int> GetUserTypesCountAsync();
        Task<bool> ExistsAsync(string typeName, int? excludeId = null);
        Task<IEnumerable<UserPagePermissionDto>> GetUserTypePermissionsAsync(int userTypeId);
        Task<Results> SetUserTypePermissionsAsync(int userTypeId, List<UserPagePermissionDto> permissions);
    }
}
