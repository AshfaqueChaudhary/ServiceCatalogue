using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.DBObjectTypeDtos;
using ServiceCatalogue.DataAccess.Repository.DBObjectTypeRepo;

namespace ServiceCatalogue.Business.Services.DBObjectTypeServices
{
    public class DBObjectTypeService : IDBObjectTypeService
    {
        private readonly ITblDBObjectTypeRepository _dbObjectTypeRepository;

        public DBObjectTypeService(ITblDBObjectTypeRepository dbObjectTypeRepository)
        {
            _dbObjectTypeRepository = dbObjectTypeRepository;
        }

        public async Task<IEnumerable<DBObjectTypeReadDto>> GetAllAsync()
        {
            var dbObjectTypes = await _dbObjectTypeRepository.GetAllAsync();
            return dbObjectTypes.Select(MapToReadDto);
        }

        public async Task<DBObjectTypeReadDto?> GetByIdAsync(int id)
        {
            var dbObjectType = await _dbObjectTypeRepository.GetByIdAsync(id);
            return dbObjectType != null ? MapToReadDto(dbObjectType) : null;
        }

        public async Task<DBObjectTypeReadDto?> GetByNameAsync(string name)
        {
            var dbObjectType = await _dbObjectTypeRepository.GetByNameAsync(name);
            return dbObjectType != null ? MapToReadDto(dbObjectType) : null;
        }

        public async Task<IEnumerable<DBObjectTypeReadDto>> SearchByKeywordAsync(string keyword)
        {
            var dbObjectTypes = await _dbObjectTypeRepository.SearchByKeywordAsync(keyword);
            return dbObjectTypes.Select(MapToReadDto);
        }

        public async Task<int> GetCountAsync()
        {
            return await _dbObjectTypeRepository.GetCountAsync();
        }

        public async Task<DBObjectTypeReadDto> CreateAsync(DBObjectTypeCreateDto createDto)
        {
            // Check if name already exists
            var existingType = await _dbObjectTypeRepository.GetByNameAsync(createDto.ObjectTypeName);
            if (existingType != null)
            {
                throw new InvalidOperationException($"DB Object Type '{createDto.ObjectTypeName}' already exists");
            }

            var dbObjectType = new TblDBObjectType
            {
                ObjectTypeName = createDto.ObjectTypeName,
                Description = createDto.Description,
                IsActive = createDto.IsActive,
                CreatedBy = createDto.CreatedBy,
                CreatedDate = DateTime.Now
            };

            var createdDbObjectType = await _dbObjectTypeRepository.CreateAsync(dbObjectType);
            return MapToReadDto(createdDbObjectType);
        }

        public async Task UpdateAsync(DBObjectTypeUpdateDto updateDto)
        {
            var existingDbObjectType = await _dbObjectTypeRepository.GetByIdAsync(updateDto.Id);
            if (existingDbObjectType == null)
                throw new ArgumentException($"DB Object Type with ID {updateDto.Id} not found");

            // Check if name already exists (excluding current record)
            var existingType = await _dbObjectTypeRepository.GetByNameAsync(updateDto.ObjectTypeName);
            if (existingType != null && existingType.Id != updateDto.Id)
            {
                throw new InvalidOperationException($"DB Object Type '{updateDto.ObjectTypeName}' already exists");
            }

            existingDbObjectType.ObjectTypeName = updateDto.ObjectTypeName;
            existingDbObjectType.Description = updateDto.Description;
            existingDbObjectType.IsActive = updateDto.IsActive;
            existingDbObjectType.LastUpdatedUser = updateDto.LastUpdatedUser;
            existingDbObjectType.LastUpdatedDate = DateTime.Now;

            await _dbObjectTypeRepository.UpdateAsync(existingDbObjectType);
        }

        public async Task DeleteAsync(int id)
        {
            var result = await _dbObjectTypeRepository.DeleteAsync(id);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.Message);
        }

        private static DBObjectTypeReadDto MapToReadDto(TblDBObjectType dbObjectType)
        {
            return new DBObjectTypeReadDto
            {
                Id = dbObjectType.Id,
                ObjectTypeName = dbObjectType.ObjectTypeName,
                Description = dbObjectType.Description,
                IsActive = dbObjectType.IsActive,
                CreatedBy = dbObjectType.CreatedBy,
                CreatedDate = dbObjectType.CreatedDate,
                LastUpdatedUser = dbObjectType.LastUpdatedUser,
                LastUpdatedDate = dbObjectType.LastUpdatedDate
            };
        }
    }
}
