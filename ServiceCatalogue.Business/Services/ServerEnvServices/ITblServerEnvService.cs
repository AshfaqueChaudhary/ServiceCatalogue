using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerEnvServices
{
    public interface ITblServerEnvService
    {
        Task<TblServerEnvReadDto> AddAsync(TblServerEnvCreateDto dto);
        Task<TblServerEnvReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<TblServerEnvReadDto>> GetAllAsync();
        Task<IEnumerable<TblServerEnvReadDto>> GetByNameAsync(string name);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<bool> UpdateAsync(TblServerEnvUpdateDto dto);
        Task<Results> DeleteAsync(int id);
    }
}
