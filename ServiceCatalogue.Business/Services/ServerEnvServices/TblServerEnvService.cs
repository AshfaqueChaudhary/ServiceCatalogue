using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;
using ServiceCatalogue.DataAccess.Repository.ITblServerEnvRepo;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerEnvServices
{
    public class TblServerEnvService : ITblServerEnvService
    {
        private readonly ITblServerEnvRepository _repository;

        public TblServerEnvService(ITblServerEnvRepository repository)
        {
            _repository = repository;
        }

        public async Task<TblServerEnvReadDto> AddAsync(TblServerEnvCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ServerEnvName))
                throw new ArgumentException("ServerEnvName cannot be empty or whitespace.");
            var serverEnvExists = await _repository.GetByNameAsync(dto.ServerEnvName) != null;
            if (serverEnvExists) throw new ArgumentException($"Server Environment with Name {dto.ServerEnvName} already exists.");
            var entity = new TblServerEnv
            {
                ServerEnvName = dto.ServerEnvName,
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.UtcNow
            };
            entity = await _repository.AddAsync(entity);
            return new TblServerEnvReadDto { Id = entity.Id, ServerEnvName = entity.ServerEnvName, IsActive = entity.IsActive, CreatedDate = entity.CreatedDate, CreatedBy = entity.CreatedBy };
        }

        public async Task<TblServerEnvReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : new TblServerEnvReadDto { Id = entity.Id, ServerEnvName = entity.ServerEnvName, IsActive = entity.IsActive, CreatedDate = entity.CreatedDate, CreatedBy = entity.CreatedBy };
        }

        public async Task<IEnumerable<TblServerEnvReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new TblServerEnvReadDto { Id = e.Id, ServerEnvName = e.ServerEnvName, IsActive = e.IsActive, CreatedDate = e.CreatedDate, CreatedBy = e.CreatedBy });
        }

        public async Task<IEnumerable<TblServerEnvReadDto>> GetByNameAsync(string name)
        {
            var entities = await _repository.GetByConditionAsync(e => e.ServerEnvName.Contains(name));
            return entities.Select(e => new TblServerEnvReadDto
            {
                Id = e.Id,
                ServerEnvName = e.ServerEnvName,
                IsActive = e.IsActive,
                CreatedDate = e.CreatedDate,
                CreatedBy = e.CreatedBy
            });
        }


        public async Task<int> GetCountAsync() => await _repository.GetCountAsync();
        public async Task<int> GetCountsAsync() => await _repository.GetCountsAsync();

        public async Task<bool> UpdateAsync(TblServerEnvUpdateDto dto)
        {
            // 1. جلب الكيان الحالي
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                return false;
            }

            // 2. التحقق من أن ServerEnvName ليس فارغًا
            if (string.IsNullOrWhiteSpace(dto.ServerEnvName))
            {
                throw new ArgumentException("ServerEnvName cannot be empty or whitespace.");
            }

            // 3. التحقق من تكرار ServerEnvName فقط إذا تغير الاسم
            if (!dto.ServerEnvName.Equals(entity.ServerEnvName, StringComparison.OrdinalIgnoreCase))
            {
                var serverEnvExists = await _repository.GetByNameAsync(dto.ServerEnvName, dto.Id) != null;
                if (serverEnvExists)
                {
                    throw new ArgumentException($"Server Environment with Name {dto.ServerEnvName} already exists.");
                }
            }

            // 4. تحديث الحقول
            entity.ServerEnvName = dto.ServerEnvName;
            entity.IsActive = dto.IsActive;
            entity.LastUpdatedUser = dto.LastUpdatedUser;
            entity.LastUpdatedDate = DateTime.UtcNow;

            // 5. حفظ التغييرات
            return await _repository.UpdateAsync(entity);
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
                return Results.Fail($"An error occurred while deleting the server environment: {ex.Message}");
            }
        }
    }
}