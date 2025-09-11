using ServiceCatalogue.Business.Dtos.ServerZoneDtos;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerZoneServices
{
    public interface IServerZoneService
    {
        Task<IEnumerable<ReadServerZoneDto>> GetAllAsync();
        Task<ReadServerZoneDto?> GetByIdAsync(int id);
        Task<IEnumerable<ReadServerZoneDto>> GetByNameOrKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<int> GetCountsAsync();
        Task<ReadServerZoneDto> CreateAsync(CreateServerZoneDto dto);
        Task<ReadServerZoneDto?> UpdateAsync(UpdateServerZoneDto dto);
        Task<Results> DeleteAsync(int id);
    }

}
