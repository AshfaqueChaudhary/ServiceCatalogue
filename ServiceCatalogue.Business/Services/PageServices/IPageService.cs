using ServiceCatalogue.Business.Dtos.PageDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.PageServices
{
    public interface IPageService
    {
        Task<IEnumerable<PageReadDto>> GetAllPagesAsync();
        Task<PageReadDto?> GetPageByIdAsync(int id);
        Task<PageReadDto> CreatePageAsync(PageCreateDto pageDto);
        Task<Results> UpdatePageAsync(PageUpdateDto pageDto);
        Task<Results> DeletePageAsync(int id);
        Task<int> GetPagesCountAsync();
        Task<bool> ExistsAsync(string pageName, int? excludeId = null);
        Task<List<PageDropdownDto>> GetPagesForDropdownAsync();
        Task<IEnumerable<PageReadDto>> GetPageHierarchyAsync();
        Task<IEnumerable<PageReadDto>> GetMainMenuPagesAsync();
        Task<IEnumerable<PageReadDto>> GetSettingsMenuPagesAsync();
        Task<IEnumerable<PageReadDto>> GetPagesByControllerAsync(string controller);
        Task<IEnumerable<PageReadDto>> GetChildPagesAsync(int parentPageId);
        Task<List<UserTypePermissionDto>> GetPagePermissionsAsync(int pageId);
        Task<Results> SavePagePermissionsAsync(int pageId, List<UserTypePermissionDto> permissions);
        Task<IEnumerable<PageReadDto>> SearchPagesAsync(PageSearchCriteriaDto criteria);

        //controller-to-page mapping
        Task<int> GetPageIdByControllerAsync(string controller, string action = "Index");
        Task<Dictionary<string, int>> GetControllerPageMappingAsync(); // For bulk caching
    }
}