using ServiceCatalogue.Api.Models; // Ensure this is the correct namespace for TblApplicationType
using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
// using ServiceCatalogue.DataAccess.Models; // Might not be needed if TblApplicationType is in Api.Models
using ServiceCatalogue.DataAccess.Repository.ApplicationTypeRepo;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ApplicationTypeServices
{
    public class ApplicationTypeService : IApplicationTypeService
    {
        private readonly IApplicationTypeRepository _repository;

        public ApplicationTypeService(IApplicationTypeRepository repository)
        {
            _repository = repository;
        }

        // --- CreateAsync and other methods remain unchanged ---
        public async Task<ApplicationTypeCreateDto> CreateAsync(ApplicationTypeCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Application Type Name is required.");
            }
            // Trim name before checking existence
            string cleanName = dto.Name.Trim();
            var applicationTypeExists = await _repository.GetByNameAsync(cleanName); // Use trimmed name
            if (applicationTypeExists != null) // Check if *any* record was found
            {
                throw new ArgumentException($"Application Type with Name {cleanName} already exists.");
            }
            var entity = new TblApplicationType // Assuming TblApplicationType is your entity model
            {
                Name = cleanName, // Save trimmed name
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy, // Ensure this property exists on TblApplicationType and comes reliably
                CreatedDate = dto.CreatedDate // Set current date/time
            };

            await _repository.AddAsync(entity);
            // Consider returning a ReadDto or the created entity ID instead of the input DTO
            return dto;
        }


        // --- Updated UpdateAsync Method ---
        public async Task UpdateAsync(ApplicationTypeUpdateDto dto)
        {
            // 1. جلب الكيان الحالي بواسطة ID
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Application Type with Id {dto.Id} not found.");
            }

            // 2. التحقق مما إذا كان الاسم سيتغير
            bool nameIsChanging = !string.Equals(entity.Name?.Trim(), dto.Name?.Trim(), StringComparison.OrdinalIgnoreCase);

            // 3. التحقق من تفرد الاسم (فقط إذا تغير الاسم)
            if (nameIsChanging)
            {
                // 3a. تأكد أن الاسم الجديد ليس فارغاً
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    throw new ArgumentException("Application Type Name cannot be empty.");
                }

                // 3b. قم بتنظيف الاسم الجديد للبحث والحفظ
                string cleanNewName = dto.Name.Trim();

                // 3c. ابحث عن *جميع* الكيانات التي قد تستخدم الاسم الجديد
                // لاحظ أن اسم المتغير تغير ليعكس أنه قد يكون مجموعة
                var conflictingApplicationType = await _repository.GetByNameAsync(cleanNewName);

                // 3d. تحقق مما إذا كانت القائمة تحتوي على أي كيان آخر (له ID مختلف)
                // نستخدم Any() للتحقق مما إذا كان *أي* عنصر في القائمة يحقق الشرط
                if (conflictingApplicationType != null && conflictingApplicationType.Id != entity.Id)
                {
                    // وجدنا عنصرًا واحدًا على الأقل في القائمة له نفس الاسم ولكن ID مختلف
                    // الحصول على ID أول عنصر مخالف فقط لعرضه في رسالة الخطأ (اختياري)
                    throw new ArgumentException($"Application Type name '{cleanNewName}' is already in use by another type (e.g., ID: {conflictingApplicationType.Id})."); // تم تحسين الرسالة قليلاً
                }
                // إذا كانت القائمة فارغة، أو تحتوي فقط على الكيان الحالي، فالاسم الجديد صالح
            }
            else // 4. إذا لم يتغير الاسم، تأكد فقط أنه لم يصبح فارغًا
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    throw new ArgumentException("Application Type Name cannot be empty.");
                }
            }

            // 5. تطبيق التغييرات على الكيان `entity`
            entity.Name = dto.Name.Trim();
            entity.IsActive = dto.IsActive;
            entity.LastUpdatedBy = dto.LastUpdatedBy;
            entity.LastUpdatedDate = DateTime.UtcNow;

            // 6. حفظ التغييرات في قاعدة البيانات
            await _repository.UpdateAsync(entity);
        }
        // --- DeleteAsync and other methods remain unchanged ---
        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                return result;
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the application type: {ex.Message}");
            }
        }

        public async Task<ApplicationTypeReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            // Map to DTO, ensure properties match between TblApplicationType and DTO
            return entity == null ? null : new ApplicationTypeReadDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsActive = entity.IsActive, // Assuming TblApplicationType has IsActive
                CreatedDate = entity.CreatedDate, // Assuming TblApplicationType has CreatedDate
                CreatedBy = entity.CreatedBy, // Assuming TblApplicationType has CreatedBy
                LastUpdatedDate = entity.LastUpdatedDate, // Assuming TblApplicationType has LastUpdatedDate
                LastUpdatedBy = entity.LastUpdatedBy // Assuming TblApplicationType has LastUpdatedBy
            };
        }

        public async Task<IEnumerable<ApplicationTypeReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(entity => new ApplicationTypeReadDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedBy = entity.LastUpdatedBy
            });
        }

        public async Task<IEnumerable<ApplicationTypeReadDto>> GetByNameOrKeywordAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) // Handle empty keyword if needed
                return Enumerable.Empty<ApplicationTypeReadDto>();

            var entities = await _repository.GetByNameOrKeywordAsync(keyword.Trim()); // Trim keyword
            return entities.Select(entity => new ApplicationTypeReadDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedBy = entity.LastUpdatedBy
            });
        }

        public async Task<int> GetCountAsync()
        {
            // Assumes GetCountAsync in repo counts active or based on specific criteria
            return await _repository.GetCountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            // Assumes GetCountsAsync in repo counts all non-deleted (if soft delete is used later) or just all
            return await _repository.GetCountsAsync();
        }
    }
}