using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.DataAccess.Repository.ApplicationRepo;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services.ApplicationServices
{
    public class ApplicationService : IApplicationService
    {
        private readonly IApplicationRepository _repository;
        public ApplicationService(IApplicationRepository repository)
        {
            _repository = repository;
        }
        public async Task AddAsync(ApplicationCreateDto dto)
        {
            //var applicationExists = await _repository.GetByNameAsync(dto.AppName) != null;
            var applicationExists = await _repository.GetByNameAndServerIdAsync(dto.AppName, dto.ServerId) != null;
            if (applicationExists)
            {
                throw new ArgumentException($"Application with Name {dto.AppName} already exists.");
            }
            if (string.IsNullOrEmpty(dto.AppName)) { throw new ArgumentException("Application Name is required."); }
            var application = new TblApplication
            {
                AppName = dto.AppName,
                AppUrl = dto.AppUrl,
                AppPort = dto.AppPort,
                AppPool = dto.AppPool,
                AppDesc = dto.AppDesc,
                AppType = dto.AppType,
                IsServiceOnline = dto.IsServiceOnline,
                ServerId = dto.ServerId,
                CreatedDate = DateTime.Now,
                IsActive = dto.IsActive,
                AppPhysicalPath = dto.AppPhysicalPath,
                CreatedBy = dto.CreatedBy
            };
            await _repository.AddAsync(application);
        }
        public async Task UpdateAsync(ApplicationUpdateDto dto)
        {
            // 1. جلب الكيان الحالي بواسطة ID
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Application with Id {dto.Id} not found.");
            }

            // 2. التحقق مما إذا كان الاسم سيتغير
            //bool nameIsChanging = !string.Equals(entity.AppName?.Trim(), dto.AppName?.Trim(), StringComparison.OrdinalIgnoreCase);

            bool nameIsChanging = !string.Equals(entity.AppName?.Trim(), dto.AppName?.Trim(), StringComparison.OrdinalIgnoreCase) || entity.ServerId != dto.ServerId;

            // 3. التحقق من تفرد الاسم (فقط إذا تغير الاسم)
            if (nameIsChanging)
            {
                // 3a. تأكد أن الاسم الجديد ليس فارغاً
                if (string.IsNullOrWhiteSpace(dto.AppName))
                {
                    throw new ArgumentException("Application Name cannot be empty.");
                }

                // 3b. قم بتنظيف الاسم الجديد للبحث والحفظ
                string cleanNewName = dto.AppName.Trim();

                // 3c. ابحث عن كيانات قد تستخدم الاسم الجديد
                //var conflictingApplication = await _repository.GetByNameAsync(cleanNewName);
                var conflictingApplication = await _repository.GetByNameAndServerIdAsync(cleanNewName, dto.ServerId);

                // 3d. تحقق مما إذا كان هناك كيان آخر (له ID مختلف)
                //if (conflictingApplication != null && conflictingApplication.Id != entity.Id)
                //{
                //    throw new ArgumentException($"Application name '{cleanNewName}' is already in use by another application (ID: {conflictingApplication.Id}).");
                //}
                if (conflictingApplication != null && conflictingApplication.Id != entity.Id)
                {
                    throw new ArgumentException($"Application name '{cleanNewName}' is already in use for this server (ID: {conflictingApplication.Id}).");
                }
            }
            else // 4. إذا لم يتغير الاسم، تأكد فقط أنه لم يصبح فارغًا
            {
                if (string.IsNullOrWhiteSpace(dto.AppName))
                {
                    throw new ArgumentException("Application Name cannot be empty.");
                }
            }

            // 5. تطبيق التغييرات على الكيان
            entity.AppName = dto.AppName.Trim();
            entity.AppUrl = dto.AppUrl;
            entity.AppPort = dto.AppPort; // نفترض إن AppPort هو int? في الـ DTO
            entity.AppPool = dto.AppPool;
            entity.AppDesc = dto.AppDesc;
            entity.AppType = dto.AppType;
            entity.IsActive = dto.IsActive;
            entity.IsServiceOnline = dto.IsServiceOnline;
            entity.ServerId = dto.ServerId;
            entity.AppPhysicalPath = dto.AppPhysicalPath;
            entity.LastUpdatedDate = DateTime.UtcNow; // استخدمنا UtcNow بدل dto.LastUpdatedDateTime

            // 6. حفظ التغييرات في قاعدة البيانات
            await _repository.UpdateAsync(entity);
        }
        public async Task<Results> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
        public async Task<ApplicationReadDto?> GetByIdAsync(int id) => (await _repository.GetByIdAsync(id))?.ToDto();
        public async Task<ApplicationReadDto?> GetByNameAsync(string name) => (await _repository.GetByNameAsync(name))?.ToDto();
        public async Task<IEnumerable<ApplicationReadDto>> GetAllAsync() => (await _repository.GetAllAsync()).Select(a => a.ToDto());
        public async Task<int> GetApplicationsCountAsync() => await _repository.GetApplicationsCountAsync();
        public async Task<int> GetApplicationsCounstAsync() => await _repository.GetApplicationsCountsAsync();
        // دالة البحث الجديدة
        public async Task<IEnumerable<ApplicationReadDto>> SearchAsync(ApplicationSearchCriteriaDto criteria)
        {
            var applications = await _repository.SearchAsync(criteria);
            return applications.Select(a => a.ToDto());
        }
    }
}
public static class ApplicationExtensions
{
    public static ApplicationReadDto ToDto(this TblApplication application)
    {
        return new ApplicationReadDto
        {
            Id = application.Id,
            AppName = application.AppName,
            AppUrl = application.AppUrl,
            IsServiceOnline = application.IsServiceOnline,
            IsActive = application.IsActive,
            AppDesc = application.AppDesc,
            AppPhysicalPath = application.AppPhysicalPath,
            AppPool = application.AppPool,
            AppPort = application.AppPort,
            AppTypeId = application.AppType, // الـ ID بتاع نوع التطبيق
            ApplicationTypeName = application.AppTypeNavigation?.Name ?? "Unknown", // الاسم من الجدول المرتبط
            CreatedBy = application.CreatedBy,
            CreatedDate = application.CreatedDate,
            LastUpdatedBy = application.LastUpdatedBy,
            ServerId = application.ServerId,
            ServerName = application.Server?.ServerName ?? "Unknown",
            LastUpdatedDate = application.LastUpdatedDate
        };
    }
}
