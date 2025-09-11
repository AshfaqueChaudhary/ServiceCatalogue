using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.DBObjectDtos;
using ServiceCatalogue.DataAccess.Repository.DBObjectRepo;

namespace ServiceCatalogue.Business.Services.DBObjectServices
{
    public class DBObjectService : IDBObjectService
    {
        private readonly ITblDBObjectRepository _dbObjectRepository;

        public DBObjectService(ITblDBObjectRepository dbObjectRepository)
        {
            _dbObjectRepository = dbObjectRepository;
        }

        public async Task<IEnumerable<DBObjectReadDto>> GetAllAsync()
        {
            var dbObjects = await _dbObjectRepository.GetAllAsync();
            return dbObjects.Select(MapToReadDto);
        }

        public async Task<DBObjectReadDto?> GetByIdAsync(int id)
        {
            var dbObject = await _dbObjectRepository.GetByIdAsync(id);
            return dbObject != null ? MapToReadDto(dbObject) : null;
        }

        public async Task<IEnumerable<DBObjectReadDto>> GetByApplicationIdAsync(int applicationId)
        {
            var dbObjects = await _dbObjectRepository.GetByApplicationIdAsync(applicationId);
            return dbObjects.Select(MapToReadDto);
        }

        public async Task<IEnumerable<DBObjectReadDto>> SearchAsync(string? objectName, int? objectTypeId, int? databaseId, int? applicationId, string? schema, string? description, bool? isActive)
        {
            var dbObjects = await _dbObjectRepository.SearchAsync(objectName, objectTypeId, databaseId, applicationId, schema, description, isActive);
            return dbObjects.Select(MapToReadDto);
        }

        public async Task<int> GetCountAsync()
        {
            return await _dbObjectRepository.GetCountAsync();
        }

        public async Task<DBObjectReadDto> CreateAsync(DBObjectCreateDto createDto)
        {
            var dbObject = new TblDBObject
            {
                ObjectName = createDto.ObjectName,
                ObjectTypeId = createDto.ObjectTypeId,  // Updated to use ObjectTypeId
                Schema = createDto.Schema,
                Description = createDto.Description,
                IsActive = createDto.IsActive,
                DatabaseId = createDto.DatabaseId,
                ApplicationId = createDto.ApplicationId,
                CreatedBy = createDto.CreatedBy,
                CreatedDate = DateTime.Now
            };

            var createdDbObject = await _dbObjectRepository.CreateAsync(dbObject);
            return MapToReadDto(createdDbObject);
        }

        public async Task UpdateAsync(DBObjectUpdateDto updateDto)
        {
            var existingDbObject = await _dbObjectRepository.GetByIdAsync(updateDto.Id);
            if (existingDbObject == null)
                throw new ArgumentException($"DB Object with ID {updateDto.Id} not found");

            existingDbObject.ObjectName = updateDto.ObjectName;
            existingDbObject.ObjectTypeId = updateDto.ObjectTypeId;  // Updated to use ObjectTypeId
            existingDbObject.Schema = updateDto.Schema;
            existingDbObject.Description = updateDto.Description;
            existingDbObject.IsActive = updateDto.IsActive;
            existingDbObject.DatabaseId = updateDto.DatabaseId;
            existingDbObject.ApplicationId = updateDto.ApplicationId;
            existingDbObject.LastUpdatedUser = updateDto.LastUpdatedUser;
            existingDbObject.LastUpdatedDate = DateTime.Now;

            await _dbObjectRepository.UpdateAsync(existingDbObject);
        }

        public async Task DeleteAsync(int id)
        {
            var result = await _dbObjectRepository.DeleteAsync(id);
            if (!result.IsSuccess)
                throw new InvalidOperationException(result.Message);
        }

        private static DBObjectReadDto MapToReadDto(TblDBObject dbObject)
        {
            return new DBObjectReadDto
            {
                Id = dbObject.Id,
                ObjectName = dbObject.ObjectName,
                ObjectTypeId = dbObject.ObjectTypeId,  // Added ObjectTypeId
                ObjectTypeName = dbObject.ObjectTypeNavigation?.ObjectTypeName,  // Added ObjectTypeName from navigation
                Schema = dbObject.Schema,
                Description = dbObject.Description,
                IsActive = dbObject.IsActive,
                DatabaseId = dbObject.DatabaseId,
                DatabaseName = dbObject.Database?.DbName,
                ApplicationId = dbObject.ApplicationId,
                ApplicationName = dbObject.Application?.AppName,
                CreatedBy = dbObject.CreatedBy,
                CreatedDate = dbObject.CreatedDate,
                LastUpdatedUser = dbObject.LastUpdatedUser,
                LastUpdatedDate = dbObject.LastUpdatedDate
            };
        }
    }
}