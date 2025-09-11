using ServiceCatalogue.DataAccess.Models;

namespace ServiceCatalogue.DataAccess.Repository.UserRepo
{
    public interface IUserRepository
    {
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<User?> GetUserByIdAsync(int userId);
        Task<User> CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int userId);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> UserExistsAsync(string userName, int? excludeUserId = null);
        Task<int> GetUsersCountAsync();
    }
}
