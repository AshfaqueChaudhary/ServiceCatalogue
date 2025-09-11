using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.UserTypeRepo
{
    public interface IUserTypeRepository
    {
        Task<IEnumerable<UserType>> GetAllAsync();
        Task<UserType?> GetByIdAsync(int id);
        Task<UserType> AddAsync(UserType userType);
        Task UpdateAsync(UserType userType);
        Task<Results> DeleteAsync(int id);
        Task<bool> ExistsAsync(string typeName, int? excludeId = null);
        Task<int> GetCountAsync();
    }
}