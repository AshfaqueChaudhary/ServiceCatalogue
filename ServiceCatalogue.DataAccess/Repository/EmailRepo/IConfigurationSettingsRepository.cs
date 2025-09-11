using ServiceCatalogue.DataAccess.Repository.Repositories;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Models
{
    public interface IConfigurationSettingsRepository : IRepository<ConfigurationSettings>
    {
        Task<ConfigurationSettings?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<ConfigurationSettings>> GetAllWithDetailsAsync();
        Task<IEnumerable<ConfigurationSettings>> SearchAsync(ConfigurationSettingsSearchCriteriaDto criteria);
    }
}