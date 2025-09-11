using ServiceCatalogue.Business.Dtos.ConfigurationDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services
{
    public interface IConfigurationSettingsService
    {
        Task<ConfigurationSettingsReadDto?> CreateConfigurationSettingsAsync(ConfigurationSettingsCreateDto dto, string userName);
        Task<ConfigurationSettingsReadDto?> UpdateConfigurationSettingsAsync(int id, ConfigurationSettingsUpdateDto dto, string userName);
        Task<Results> DeleteAsync(int id);
        Task<ConfigurationSettingsReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<ConfigurationSettingsReadDto>> GetAllAsync();
        Task<int> GetConfigurationCountAsync(); // Active count
        Task<int> GetConfigurationCountsAsync(); // Total count
        Task<IEnumerable<ConfigurationSettingsReadDto>> SearchAsync(ConfigurationSettingsSearchCriteriaDto criteria);
    }
}