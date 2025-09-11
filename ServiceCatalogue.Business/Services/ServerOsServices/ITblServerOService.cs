using ServiceCatalogue.Business.Dtos.ServerOsDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerOsServices
{
    public interface ITblServerOService
    {
        Task AddAsync(TblServerOCreateDto dto);
        Task<bool> UpdateAsync(TblServerOUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<TblServerODto?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerODto>> GetAllAsync();
        Task<IEnumerable<TblServerODto>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
    }
}
