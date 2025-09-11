using ServiceCatalogue.Api.Models; // افترض أن هذا Namespace مطلوب، قد لا يكون كذلك
using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.DataAccess.Repository.ServerOsVerRepo;
using ServiceCatalogue.Shared.Response;
using Microsoft.AspNetCore.Http;

namespace ServiceCatalogue.Business.Services.ServerOsVerServices
{
    public class ServerOsVersionService : IServerOsVersionService
    {
        private readonly IServerOsVersionRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // حقن Repository عبر الـ Dependency Injection
        public ServerOsVersionService(IServerOsVersionRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public async Task CreateAsync(ServerOsVersionCreateDto dto)
        {
            try
            {
                // التحقق الأساسي من الـ DTO
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto), "ServerOsVersionCreateDto cannot be null.");

                // التحقق من الاسم المطلوب وإزالة المسافات الزائدة
                var trimmedName = dto.ServerOsverName?.Trim(); // Trim whitespace
                if (string.IsNullOrWhiteSpace(trimmedName))
                    throw new ArgumentException("Server OS Version Name is required.", nameof(dto.ServerOsverName));

                // جلب UserName من التوكن
                var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new InvalidOperationException("Unable to retrieve UserName from authentication token.");

                // *** التصحيح: التحقق من وجود الاسم في قاعدة البيانات ***
                // تأكد من أن GetByNameAsync يبحث بشكل صحيح (مثل تجاهل حالة الأحرف إذا لزم الأمر)
                var existingEntity = await _repository.GetByNameAsync(trimmedName);
                if (existingEntity != null)
                {
                    // إذا وجد سجل بنفس الاسم، ارمِ استثناءً
                    throw new ArgumentException($"Server OS Version with Name '{trimmedName}' already exists.");
                }

                // إنشاء الكيان الجديد
                var entity = new TblServerOSVersion
                {
                    ServerOSVerName = trimmedName, // استخدم الاسم بعد إزالة المسافات
                    IsActive = dto.IsActive,
                    CreatedBy = userName, // تسجيل UserName من التوكن
                    CreatedDate = DateTime.UtcNow
                };

                // لا حاجة للتحقق من قيمة entity.ServerOSVerName مرة أخرى هنا

                // إضافة الكيان إلى قاعدة البيانات
                await _repository.AddAsync(entity);
            }
            catch (ArgumentException ex) // التقاط أخطاء التحقق (بما في ذلك الاسم المكرر)
            {
                // إعادة رمي الاستثناء للسماح بمعالجته في طبقة أعلى
                throw;
            }
            catch (InvalidOperationException ex) // التقاط خطأ الحصول على اسم المستخدم
            {
                throw;
            }
            catch (Exception ex) // التقاط أي أخطاء أخرى غير متوقعة
            {
                // تسجيل الخطأ هنا قد يكون مفيداً
                // Log.Error(ex, "Error occurred during Server OS Version creation.");
                throw new Exception("An error occurred while creating the Server OS Version.", ex);
            }
        }

        public async Task UpdateAsync(ServerOsVersionUpdateDto dto)
        {
            try
            {
                // التحقق الأساسي من الـ DTO
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto), "ServerOsVersionUpdateDto cannot be null.");

                // التحقق من الاسم المطلوب وإزالة المسافات الزائدة
                var trimmedName = dto.ServerOsverName?.Trim(); // Trim whitespace
                if (string.IsNullOrWhiteSpace(trimmedName))
                    throw new ArgumentException("Server OS Version Name is required.", nameof(dto.ServerOsverName));

                // جلب UserName من التوكن
                var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new InvalidOperationException("Unable to retrieve UserName from authentication token.");

                // جلب الكيان الحالي من قاعدة البيانات
                var entity = await _repository.GetByIdAsync(dto.Id);
                if (entity == null)
                    throw new KeyNotFoundException($"Server OS Version with ID {dto.Id} does not exist.");

                // *** التصحيح: التحقق من تفرد الاسم فقط إذا تغير الاسم ***
                // قارن الاسم الجديد (بعد إزالة المسافات وتجاهل حالة الأحرف) بالاسم الحالي
                bool isNameChanging = !string.Equals(entity.ServerOSVerName, trimmedName, StringComparison.OrdinalIgnoreCase);

                if (isNameChanging)
                {
                    // إذا تغير الاسم، تحقق مما إذا كان الاسم الجديد مستخدماً بالفعل من قبل كيان آخر
                    var existingEntityWithNewName = await _repository.GetByNameAsync(trimmedName);
                    // تأكد من أن الكيان الموجود (إذا وجد) ليس هو نفسه الكيان الذي نقوم بتحديثه
                    if (existingEntityWithNewName != null && existingEntityWithNewName.Id != entity.Id)
                    {
                        throw new ArgumentException($"Server OS Version with Name '{trimmedName}' already exists.");
                    }
                }

                // تحديث بيانات الكيان
                entity.ServerOSVerName = trimmedName; // استخدم الاسم بعد إزالة المسافات
                entity.IsActive = dto.IsActive;
                entity.LastUpdatedUser = userName; // تسجيل UserName كنص
                entity.LastUpdatedDate = DateTime.UtcNow;

                // حفظ التغييرات في قاعدة البيانات
                await _repository.UpdateAsync(entity);
            }
            catch (ArgumentException ex) // التقاط أخطاء التحقق (بما في ذلك الاسم المكرر)
            {
                throw;
            }
            catch (KeyNotFoundException ex) // التقاط خطأ عدم العثور على الكيان
            {
                throw;
            }
            catch (InvalidOperationException ex) // التقاط خطأ الحصول على اسم المستخدم
            {
                throw;
            }
            catch (Exception ex) // التقاط أي أخطاء أخرى غير متوقعة
            {
                // تسجيل الخطأ هنا قد يكون مفيداً
                // Log.Error(ex, "Error occurred during Server OS Version update.");
                throw new Exception("An error occurred while updating the Server OS Version.", ex);
            }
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
                return Results.Fail($"An error occurred while deleting the server OS version: {ex.Message}");
            }
        }

        public async Task<ServerOsVersionReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            // تحويل الكيان إلى Read DTO
            return MapToReadDto(entity); // استخدام دالة مساعدة للتحويل
        }

        public async Task<IEnumerable<ServerOsVersionReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            // استخدام دالة مساعدة للتحويل لتجنب تكرار الكود
            return entities.Select(MapToReadDto);
        }

        public async Task<IEnumerable<ServerOsVersionReadDto>> GetByNameOrKeywordAsync(string keyword)
        {
            // تأكد من معالجة keyword الفارغ أو null إذا لزم الأمر
            if (string.IsNullOrWhiteSpace(keyword))
                return Enumerable.Empty<ServerOsVersionReadDto>(); // أو إرجاع الكل حسب المتطلبات

            var entities = await _repository.GetByNameOrKeywordAsync(keyword);
            return entities.Select(MapToReadDto);
        }

        public async Task<int> GetCountAsync() // تم إزالة الدالة المكررة GetCountsAsync
        {
            return await _repository.GetCountAsync();
        }

        // دالة مساعدة لتقليل تكرار كود التحويل
        private ServerOsVersionReadDto MapToReadDto(TblServerOSVersion entity)
        {
            return new ServerOsVersionReadDto
            {
                Id = entity.Id,
                ServerOsverName = entity.ServerOSVerName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedUser = entity.LastUpdatedUser
            };
        }

        public async Task<int> GetCountsAsync()
        {
            return await _repository.GetCountsAsync();
        }
    }
}