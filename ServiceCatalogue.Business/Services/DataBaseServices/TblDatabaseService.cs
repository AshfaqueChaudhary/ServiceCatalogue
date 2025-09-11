using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.DataAccess.Repository.DataBaseRepo;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.DataBaseServices
{
    public class TblDatabaseService : ITblDatabaseService
    {
        private readonly ITblDatabaseRepository _repository;

        public TblDatabaseService(ITblDatabaseRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<TblDatabaseReadDto> CreateAsync(TblDatabaseCreateDto dto)
        {
            try
            {
                if (dto == null) throw new ArgumentNullException(nameof(dto));
                if (string.IsNullOrEmpty(dto.DbName)) throw new ArgumentException("Database Name is required.");
                if (dto.ServerId <= 0) throw new ArgumentException("ServerId must be greater than zero.");

                // التحقق مما إذا كان الاسم موجودًا بالفعل
                var existingDatabase = await _repository.GetByNameAsync(dto.DbName.Trim());
                if (existingDatabase != null)
                {
                    throw new InvalidOperationException("A database with the same name already exists.");
                }

                var entity = new TblDatabase
                {
                    DbName = dto.DbName.Trim(),
                    DbDesc = dto.DbDesc?.Trim(),
                    ServerId = dto.ServerId,
                    IsActive = dto.IsActive,
                    DbTypeId = dto.DbTypeId,
                    DbNeedToMoveToRAC = dto.DbNeedToMoveToRac,
                    DbMovedToRAC = dto.DbMovedToRac,
                    CreatedBy = dto.CreatedBy,
                    CreatedDate = DateTime.UtcNow
                };

                var createdEntity = await _repository.CreateAsync(entity);
                return ConvertToDto(createdEntity);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<TblDatabaseReadDto> UpdateAsync(TblDatabaseUpdateDto dto)
        {
            // 1. التحقق من أن الـ DTO ليس null
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            // 2. جلب الكيان الحالي بواسطة ID
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Database with ID {dto.Id} not found.");
            }

            // 3. التحقق مما إذا كان الاسم سيتغير
            bool nameIsChanging = !string.Equals(entity.DbName?.Trim(), dto.DbName?.Trim(), StringComparison.OrdinalIgnoreCase);

            // 4. التحقق من تفرد الاسم (فقط إذا تغير الاسم)
            if (nameIsChanging)
            {
                // 4a. تأكد أن الاسم الجديد ليس فارغًا
                if (string.IsNullOrWhiteSpace(dto.DbName))
                {
                    throw new ArgumentException("Database Name cannot be empty.");
                }

                // 4b. قم بتنظيف الاسم الجديد للبحث والحفظ
                string cleanNewName = dto.DbName.Trim();

                // 4c. ابحث عن كيانات قد تستخدم الاسم الجديد
                var conflictingDatabase = await _repository.GetByNameAsync(cleanNewName);

                // 4d. تحقق مما إذا كان هناك كيان آخر (له ID مختلف)
                if (conflictingDatabase != null && conflictingDatabase.Id != entity.Id)
                {
                    throw new ArgumentException($"Database name '{cleanNewName}' is already in use by another database (ID: {conflictingDatabase.Id}).");
                }
            }
            else // 5. إذا لم يتغير الاسم، تأكد فقط أنه لم يصبح فارغًا
            {
                if (string.IsNullOrWhiteSpace(dto.DbName))
                {
                    throw new ArgumentException("Database Name cannot be empty.");
                }
            }

            // 6. تطبيق التغييرات على الكيان
            entity.DbName = dto.DbName?.Trim();
            entity.DbDesc = dto.DbDesc?.Trim();
            entity.DbTypeId = dto.DbTypeId;
            entity.ServerId = dto.ServerId;
            entity.IsActive = dto.IsActive;
            entity.DbNeedToMoveToRAC = dto.DbNeedToMoveToRac;
            entity.DbMovedToRAC = dto.DbMovedToRac;
            entity.LastUpdatedBy = dto.LastUpdatedBy;
            entity.LastUpdatedDate = DateTime.UtcNow;

            // 7. حفظ التغييرات في قاعدة البيانات
            var updatedEntity = await _repository.UpdateAsync(entity);
            return ConvertToDto(updatedEntity);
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
                return Results.Fail($"An error occurred while deleting the database: {ex.Message}");
            }
        }

        public async Task<TblDatabaseReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity != null ? ConvertToDto(entity) : null;
        }

        public async Task<IEnumerable<TblDatabaseReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(entity => ConvertToDto(entity));
        }

        public async Task<int> GetCountAsync()
        {
            return await _repository.GetCountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _repository.GetCountsAsync();
        }

        public async Task<IEnumerable<TblDatabaseReadDto>> GetByNameOrKeywordAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Enumerable.Empty<TblDatabaseReadDto>();

            var entities = await _repository.GetByNameOrKeywordAsync(keyword.Trim());
            return entities.Select(entity => ConvertToDto(entity));
        }

        // تحويل الكيان إلى DTO لتجنب تكرار الكود
        private static TblDatabaseReadDto ConvertToDto(TblDatabase entity)
        {
            return new TblDatabaseReadDto
            {
                Id = entity.Id,
                DbName = entity.DbName,
                DbDesc = entity.DbDesc,
                ServerId = entity.ServerId,
                IsActive = entity.IsActive,
                DbTypeId = entity.DbTypeId,
                DbNeedToMoveToRac = entity.DbNeedToMoveToRAC,
                DbMovedToRac = entity.DbMovedToRAC,
                //CreatedBy = entity.CreatedBy.ToString(),
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                LastUpdatedBy = entity.LastUpdatedBy.ToString(),
                LastUpdatedDate = entity.LastUpdatedDate,
                ServerName = entity.Server?.ServerName, // تأكد إن Server مش null
            };
        }
        // دالة البحث الجديدة
        public async Task<IEnumerable<TblDatabaseReadDto>> SearchAsync(TblDatabaseSearchCriteriaDto criteria)
        {
            var entities = await _repository.SearchAsync(criteria);
            return entities.Select(entity => ConvertToDto(entity));
        }
        // إضافة دالة في السيرفس
        public async Task<IEnumerable<VServerViewDto>> GetDatabaseServersAsync()
        {
            var entities = await _repository.GetDatabaseServersAsync();
            return entities.Select(entity => MapToViewDto(entity));
        }
        // Add the missing MapToViewDto method to resolve the CS0103 error.
        private static VServerViewDto MapToViewDto(TblServer entity)
        {
            return new VServerViewDto
            {
                Id = entity.Id,
                ServerName = entity.ServerName,
                ServerIP = entity.ServerIP,
                ServerOSId = entity.ServerOS,
                ServerOSVerId = entity.OSVersion,
                ServerTypeId = entity.ServerType,
                database = entity.DataBaseId,
                ServerEnvId = entity.ServerEnv,
                ServerOwnerId = entity.Owner,
                Description = entity.Description,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedBy = entity.LastUpdatedBy,
                Zone = entity.Zone,
                DomainId = entity.DomainId
            };
        }

    }
}
