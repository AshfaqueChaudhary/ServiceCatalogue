using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.ServersServices
{
    public interface IVServerService
    {
        Task<VServerViewDto?> CreateAsync(VServerCreateDto dto, int currentUserId);
        Task<VServerViewDto?> GetByIdAsync(int id);
        Task<IEnumerable<VServerViewDto>> GetAllAsync();
        Task<VServerViewDto?> UpdateAsync(VServerUpdateDto dto, int currentUserId);
        Task<Results> DeleteAsync(int id);
        Task<VServerViewDto?> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        //Task<IEnumerable<VServerViewDto>> SearchAsync(TblServer criteria1, ServerSearchCriteriaDto criteria);

        //new 
        Task<IEnumerable<VServerViewDto>> SearchAsync(ServerSearchCriteriaDto criteria);

        // Optional: if you want to use the alternate new search version instead
        // Task<IEnumerable<VServerViewDto>> SearchAsync(ServerSearchCriteriaDto criteria);
    }
}
