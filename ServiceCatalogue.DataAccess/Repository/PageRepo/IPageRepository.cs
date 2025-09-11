using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Repository.PageRepo
{
    public interface IPageRepository
    {
        Task<IEnumerable<Page>> GetAllPagesAsync();
        Task<Page?> GetPageByIdAsync(int id);
        Task<Page> CreatePageAsync(Page page);
        Task UpdatePageAsync(Page page);
        Task DeletePageAsync(int id);
        Task<bool> PageExistsAsync(string pageName, int? excludeId = null);
        Task<int> GetPagesCountAsync();
        Task<IEnumerable<Page>> GetMainMenuPagesAsync();
        Task<IEnumerable<Page>> GetSettingsMenuPagesAsync();
        Task<IEnumerable<Page>> GetPagesByControllerAsync(string controller);
        Task<IEnumerable<Page>> GetChildPagesAsync(int parentPageId);
        Task<bool> HasPermissionsAsync(int pageId);
        Task<IEnumerable<Page>> SearchPagesAsync(PageSearchCriteriaDto criteria);
    }
}