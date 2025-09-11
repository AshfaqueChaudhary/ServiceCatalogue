using ServiceCatalogue.Business.Dtos.ServerTypeDto;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerTypeServices
{
    public interface ITblServerTypeService
    {
        Task<TblServerTypeReadDto> CreateAsync(TblServerTypeCreateDto dto);
        Task<TblServerTypeReadDto> UpdateAsync(TblServerTypeUpdateDto dto);
        Task<Results> DeleteAsync(int id);
        Task<TblServerTypeReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerTypeReadDto>> GetAllAsync();
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<IEnumerable<TblServerTypeReadDto>> GetByNameOrKeywordAsync(string keyword);
    }

}
