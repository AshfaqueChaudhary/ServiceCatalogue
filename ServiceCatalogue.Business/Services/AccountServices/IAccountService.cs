using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.AccountServices
{
    public interface IAccountService
    {
        Task AddAsync(AccountCreateDto dto);
        Task UpdateAsync(AccountUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<AccountReadDto> GetByIdAsync(int id);
        Task<AccountReadDto> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<IEnumerable<AccountReadDto>> GetAllAsync();
        Task<IEnumerable<AccountReadDto>> SearchByKeywordAsync(string keyword);
        Task<IEnumerable<AccountReadDto>> SearchAsync(AccountSearchCriteriaDto criteria);
    }
}
