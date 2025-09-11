using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.DataBaseServices
{
    public interface ITblDatabaseService
    {
        Task<TblDatabaseReadDto> CreateAsync(TblDatabaseCreateDto dto);
        Task<TblDatabaseReadDto> UpdateAsync(TblDatabaseUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<TblDatabaseReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<TblDatabaseReadDto>> GetAllAsync();
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<IEnumerable<TblDatabaseReadDto>> GetByNameOrKeywordAsync(string keyword);
        Task<IEnumerable<TblDatabaseReadDto>> SearchAsync(TblDatabaseSearchCriteriaDto criteria); // دالة جديدة
        Task<IEnumerable<VServerViewDto>> GetDatabaseServersAsync();

    }

}
