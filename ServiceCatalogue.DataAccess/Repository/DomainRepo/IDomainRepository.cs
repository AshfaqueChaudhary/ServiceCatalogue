using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.DataAccess.Repository.DomainRepo
{
    public interface IDomainRepository
    {
        Task AddAsync(TblDomain domain);
        Task<TblDomain> GetByIdAsync(int id);
        Task<IEnumerable<TblDomain>> GetAllAsync();
        Task<TblDomain?> GetByNameAsync(string name);

        Task UpdateAsync(TblDomain domain);
        Task<Results> DeleteAsync(int id);
        Task<int> GetDomainsCountAsync();
        Task<int> GetDomainsCountsAsync();
        Task<bool> ApplicationExistsAsync(int applicationId); // Add this method to the interface
        Task<IEnumerable<TblDomain>> SearchAsync(DomainSearchCriteriaDto criteria);
    }
}
