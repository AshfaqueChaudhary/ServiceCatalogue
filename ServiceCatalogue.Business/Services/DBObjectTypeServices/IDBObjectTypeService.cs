using ServiceCatalogue.Business.Dtos.DBObjectTypeDtos;

namespace ServiceCatalogue.Business.Services.DBObjectTypeServices
{
    public interface IDBObjectTypeService
    {
        Task<IEnumerable<DBObjectTypeReadDto>> GetAllAsync();
        Task<DBObjectTypeReadDto?> GetByIdAsync(int id);
        Task<DBObjectTypeReadDto?> GetByNameAsync(string name);
        Task<IEnumerable<DBObjectTypeReadDto>> SearchByKeywordAsync(string keyword);
        Task<int> GetCountAsync();
        Task<DBObjectTypeReadDto> CreateAsync(DBObjectTypeCreateDto createDto);
        Task UpdateAsync(DBObjectTypeUpdateDto updateDto);
        Task DeleteAsync(int id);
    }
}
