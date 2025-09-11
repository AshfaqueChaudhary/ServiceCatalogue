using ServiceCatalogue.Business.Dtos.DomainDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.DomainServices
{
    public interface IDomainService
    {
        Task AddAsync(DomainCreateDto dto);
        Task<DomainReadDto> GetByIdAsync(int id);
        Task<IEnumerable<DomainReadDto>> GetAllAsync();
        Task<DomainReadDto> GetByNameAsync(string name);
        Task UpdateAsync(DomainUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<int> GetDomainsCountAsync();
        Task<int> GetDomainsCountsAsync();
        Task<IEnumerable<DomainReadDto>> SearchAsync(DomainSearchCriteriaDto criteria);
    }
}
