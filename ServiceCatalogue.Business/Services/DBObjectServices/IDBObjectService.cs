using ServiceCatalogue.Business.Dtos.DBObjectDtos;

namespace ServiceCatalogue.Business.Services.DBObjectServices
{
    public interface IDBObjectService
    {
        Task<IEnumerable<DBObjectReadDto>> GetAllAsync();
        Task<DBObjectReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<DBObjectReadDto>> GetByApplicationIdAsync(int applicationId);
        Task<IEnumerable<DBObjectReadDto>> SearchAsync(string? objectName, int? objectTypeId, int? databaseId, int? applicationId, string? schema, string? description, bool? isActive);
        Task<int> GetCountAsync();
        Task<DBObjectReadDto> CreateAsync(DBObjectCreateDto createDto);
        Task UpdateAsync(DBObjectUpdateDto updateDto);
        Task DeleteAsync(int id);
    }
}