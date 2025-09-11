using ServiceCatalogue.DataAccess.Repository.Repositories;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Models
{
    public interface IEmailSettingsRepository : IRepository<EmailSettings>
    {
        Task<bool> AreAllExistAsync(IEnumerable<int> ids);
        Task<EmailSettings?> GetByEmailNameAsync(string emailName);
        // Override methods if specific includes are needed for basic operations
        Task<EmailSettings?> GetByIdWithConfigurationsAsync(int id);
        Task<IEnumerable<EmailSettings>> GetAllWithConfigurationsAsync();
        Task<EmailSettings?> GetByIdWithAllDetailsAsync(int id);

        Task<IEnumerable<EmailSettings>> SearchAsync(EmailSettingsSearchCriteriaDto criteria);
    }
}