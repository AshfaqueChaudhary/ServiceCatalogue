using ServiceCatalogue.Business.Dtos.UserDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.UserServices
{
    public interface IUserService
    {
        Task<IEnumerable<UserReadDto>> GetAllUsersAsync();
        Task<UserReadDto?> GetUserByIdAsync(int id);
        Task<UserReadDto?> GetUserByUserNameAsync(string userName);
        Task<UserReadDto> CreateUserAsync(UserCreateDto userDto);
        Task<Results> UpdateUserAsync(UserUpdateDto userDto);
        Task<Results> DeleteUserAsync(int id);
        Task<IEnumerable<UserReadDto>> SearchUsersAsync(Shared.Search.UserSearchCriteriaDto criteria);
        Task<int> GetUsersCountAsync();
        Task<bool> UserExistsAsync(string userName, int? excludeUserId = null);
        Task<Results> ChangePasswordAsync(int userId, string newPassword, int updatedBy);
        Task<Results> UpdateTokenExpiryAsync(int userId, int tokenExpiryMinutes, int updatedBy);
    }
}