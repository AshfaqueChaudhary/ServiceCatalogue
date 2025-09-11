using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerTypeDto;
using ServiceCatalogue.DataAccess.Repository.ServerTypeRepo;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerTypeServices
{
    public class TblServerTypeService : ITblServerTypeService
    {
        private readonly ITblServerTypeRepository _repository;

        public TblServerTypeService(ITblServerTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<TblServerTypeReadDto> CreateAsync(TblServerTypeCreateDto dto)
        {
            var serverTypeExists = await _repository.GetByNameAsync(dto.ServerTypeName) != null;
            if (serverTypeExists) throw new ArgumentException($"Server Type with Name {dto.ServerTypeName} already exists.");
            if (string.IsNullOrWhiteSpace(dto.ServerTypeName)) throw new ArgumentException("Server Type Name is required.");
            var entity = new TblServerType
            {
                ServerTypeName = dto.ServerTypeName,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy
            };

            var createdEntity = await _repository.CreateAsync(entity);

            return new TblServerTypeReadDto
            {
                Id = createdEntity.Id,
                ServerTypeName = createdEntity.ServerTypeName,
                IsActive = createdEntity.IsActive,
                CreatedDate = createdEntity.CreatedDate,
                CreatedBy = createdEntity.CreatedBy,
                LastUpdatedDate = createdEntity.LastUpdatedDate,
                LastUpdatedUser = createdEntity.LastUpdatedUser
            };
        }

        public async Task<TblServerTypeReadDto> UpdateAsync(TblServerTypeUpdateDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null) throw new Exception("Server Type not found");

            // التحقق من تكرار الاسم بس لو الاسم اتغير
            if (dto.ServerTypeName != entity.ServerTypeName)
            {
                if (string.IsNullOrWhiteSpace(dto.ServerTypeName))
                    throw new ArgumentException("Server Type Name is required.");

                var serverTypeExists = await _repository.GetByNameAsync(dto.ServerTypeName);
                if (serverTypeExists != null && serverTypeExists.Id != dto.Id)
                    throw new ArgumentException($"Server Type with Name {dto.ServerTypeName} already exists.");
            }

            // تحديث الحقول
            entity.ServerTypeName = dto.ServerTypeName;
            entity.IsActive = dto.IsActive;
            entity.LastUpdatedDate = DateTime.UtcNow;
            entity.LastUpdatedUser = dto.LastUpdatedUser;

            var updatedEntity = await _repository.UpdateAsync(entity);

            // إرجاع DTO
            return new TblServerTypeReadDto
            {
                Id = updatedEntity.Id,
                ServerTypeName = updatedEntity.ServerTypeName,
                IsActive = updatedEntity.IsActive,
                CreatedDate = updatedEntity.CreatedDate,
                CreatedBy = updatedEntity.CreatedBy,
                LastUpdatedDate = updatedEntity.LastUpdatedDate,
                LastUpdatedUser = updatedEntity.LastUpdatedUser
            };
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                return result;
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server type: {ex.Message}");
            }
        }

        public async Task<TblServerTypeReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            return new TblServerTypeReadDto
            {
                Id = entity.Id,
                ServerTypeName = entity.ServerTypeName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedUser = entity.LastUpdatedUser
            };
        }

        public async Task<IEnumerable<TblServerTypeReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(entity => new TblServerTypeReadDto
            {
                Id = entity.Id,
                ServerTypeName = entity.ServerTypeName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedUser = entity.LastUpdatedUser
            }).ToList();
        }

        public async Task<int> GetCountAsync()
        {
            return await _repository.GetCountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _repository.GetCountsAsync();
        }

        public async Task<IEnumerable<TblServerTypeReadDto>> GetByNameOrKeywordAsync(string keyword)
        {
            var entities = await _repository.GetByNameOrKeywordAsync(keyword);
            return entities.Select(entity => new TblServerTypeReadDto
            {
                Id = entity.Id,
                ServerTypeName = entity.ServerTypeName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedUser = entity.LastUpdatedUser
            }).ToList();
        }
    }


}
