using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.DataAccess.Repository.ServersServices;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Business.Services.ServersServices
{
    public class VServerService : IVServerService
    {
        private readonly IServerRepository _repository;

        public VServerService(IServerRepository repository)
        {
            _repository = repository;
        }

        public async Task<VServerViewDto?> CreateAsync(VServerCreateDto dto, int currentUserId)
        {
            var serverExists = await _repository.GetByNameAsync(dto.ServerName) != null;
            if (serverExists) throw new ArgumentException($"Server with Name {dto.ServerName} already exists.");
            if (string.IsNullOrWhiteSpace(dto.ServerName)) throw new ArgumentException("Server Name is required.");
            var server = new TblServer
            {
                ServerName = dto.ServerName,
                ServerIP = dto.ServerIP,
                ServerOS = dto.ServerOSId,
                OSVersion = dto.ServerOSVerId,
                ServerEnv = dto.ServerEnvId,
                ServerType = dto.ServerTypeId,
                Owner = dto.ServerOwnerId,
                Description = dto.Description,
                IsActive = dto.IsActive,
                Zone = dto.ServerZoneId,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = currentUserId // المستخدم الحالي
            };

            var createdServer = await _repository.CreateAsync(server);
            return createdServer != null ? MapToViewDto(createdServer) : null;
        }

        public async Task<VServerViewDto?> GetByIdAsync(int id)
        {
            var server = await _repository.GetByIdAsync(id);
            return server != null ? MapToViewDto(server) : null;
        }

        public async Task<IEnumerable<VServerViewDto>> GetAllAsync()
        {
            var servers = await _repository.GetAllAsync();
            return servers.Select(server => MapToViewDto(server));
        }

        public async Task<VServerViewDto?> UpdateAsync(VServerUpdateDto dto, int currentUserId)
        {
            // 1. جلب السيرفر الحالي من قاعدة البيانات
            var server = await _repository.GetByIdAsync(dto.Id);
            if (server == null)
            {
                // يمكنك إرجاع null أو إطلاق Exception هنا حسب تصميمك
                // Log.Warning($"Server with ID {dto.Id} not found for update.");
                return null; // أو throw new KeyNotFoundException($"Server with Id {dto.Id} not found.");
            }

            // 2. التحقق من الاسم المطلوب وتفرده (فقط إذا تغير الاسم)
            // نقارن الاسم القادم من الـ DTO مع الاسم الحالي في قاعدة البيانات (بعد إزالة المسافات الزائدة وتحويل الحالة إذا لزم الأمر للتوحيد)
            bool nameIsChanging = !string.Equals(server.ServerName?.Trim(), dto.ServerName?.Trim(), StringComparison.OrdinalIgnoreCase); // تجاهل حالة الأحرف والمسافات

            if (nameIsChanging) // فقط إذا كان الاسم سيتغير
            {
                // تحقق من أن الاسم الجديد غير فارغ
                if (string.IsNullOrWhiteSpace(dto.ServerName))
                {
                    throw new ArgumentException("Server Name cannot be empty.");
                }

                // ابحث عن سيرفر *آخر* يستخدم الاسم الجديد
                var conflictingServer = await _repository.GetByNameAsync(dto.ServerName.Trim()); // ابحث بالاسم الجديد

                // إذا وجدنا سيرفر بنفس الاسم، وتأكدنا أنه *ليس* السيرفر الذي نقوم بتحديثه حاليًا
                if (conflictingServer != null && conflictingServer.Id != server.Id) // <-- الشرط الأهم هنا
                {
                    // هنا فقط نمنع التحديث لأن الاسم مستخدم من قبل سيرفر آخر
                    throw new ArgumentException($"Server name '{dto.ServerName}' is already in use by another server (ID: {conflictingServer.Id}).");
                }
                // إذا كان conflictingServer هو نفسه server.Id (نادر ولكن ممكن إذا كان البحث غير دقيق)، أو إذا كان null، فالاسم الجديد متاح.
            }
            else // إذا لم يتغير الاسم، لا نزال نحتاج للتأكد أنه ليس فارغًا (قد يكون المستخدم مسحه عن طريق الخطأ)
            {
                if (string.IsNullOrWhiteSpace(dto.ServerName))
                {
                    throw new ArgumentException("Server Name cannot be empty.");
                }
                // لا حاجة للتحقق من التكرار إذا لم يتغير الاسم
            }


            // --- استمرار عملية التحديث ---

            // 3. تطبيق التغييرات الأخرى على الكائن `server`
            server.ServerName = dto.ServerName.Trim(); // قم بتخزين الاسم بعد إزالة المسافات
            server.ServerIP = dto.ServerIP;
            server.ServerOS = dto.ServerOSId; // تأكد من أن هذه الخصائص تتطابق مع أنواع الأعمدة في المودل
            server.OSVersion = dto.ServerOSVerId;
            server.Zone = dto.ServerZoneId;
            server.ServerEnv = dto.ServerEnvId;
            server.ServerType = dto.ServerTypeId;
            server.Owner = dto.ServerOwnerId; // تأكد من أن هذا هو الاسم الصحيح للخاصية (لا يوجد تكرار)
            server.Description = dto.Description;
            server.IsActive = dto.IsActive;
            server.LastUpdatedDate = DateTime.UtcNow; // استخدم التوقيت العالمي المنسق
            server.LastUpdatedBy = currentUserId; // تأكد من أن النوع مطابق (int?)

            // 4. حفظ التغييرات في قاعدة البيانات
            try
            {
                var updatedServer = await _repository.UpdateAsync(server);
                if (updatedServer == null)
                {
                    // قد يحدث هذا إذا كان هناك خطأ أثناء التحديث أو إذا كان الريبوزيتوري لا يرجع الكائن المحدث
                    // Log.Error($"Failed to update server with ID {dto.Id} in the repository.");
                    // يمكنك إرجاع null أو إطلاق Exception
                    return null; // أو throw new Exception("Failed to update server.");
                }
                // 5. تحويل النتيجة إلى DTO وإرجاعها
                return MapToViewDto(updatedServer); // تأكد من أن دالة MapToViewDto تتعامل مع updatedServer بشكل صحيح
            }
            catch (DbUpdateConcurrencyException ex) // التعامل مع أخطاء التزامن المحتملة
            {
                // Log.Error(ex, $"Concurrency error updating server {dto.Id}.");
                throw new Exception("The server data was modified by another user. Please refresh and try again.", ex);
            }
            catch (DbUpdateException ex) // التعامل مع أخطاء قاعدة البيانات الأخرى
            {
                // Log.Error(ex, $"Database error updating server {dto.Id}.");
                throw new Exception("An error occurred while saving the server data.", ex);
            }
            // أزل الـ catch (Exception) العام لأنه يخفي الأخطاء المحددة
        }

        public async Task<Results> DeleteAsync(int id)
        {
            // بس نادي على الـ Repository وارجع الـ Result
            return await _repository.DeleteAsync(id);
        }

        public async Task<VServerViewDto?> GetByNameAsync(string name)
        {
            var server = await _repository.GetByNameAsync(name);
            return server != null ? MapToViewDto(server) : null;
        }

        public async Task<int> GetCountAsync()
        {
            return await _repository.GetCountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _repository.GetCountsAsync();
        }

        private VServerViewDto MapToViewDto(TblServer server)
        {
            return new VServerViewDto
            {
                Id = server.Id,
                ServerName = server.ServerName,
                ServerIP = server.ServerIP,
                ServerOSName = server.ServerOSNavigation?.ServerOSName ?? "Unknown",
                ServerOSId = server.ServerOSNavigation?.Id ?? 0,
                ServerOSVerName = server.OSVersionNavigation?.ServerOSVerName ?? "Unknown",
                ServerOSVerId = server.OSVersionNavigation?.Id ?? 0,
                ServerEnvName = server.ServerEnvNavigation?.ServerEnvName ?? "Unknown",
                ServerEnvId = server.ServerEnvNavigation?.Id ?? 0,
                ServerTypeName = server.ServerTypeNavigation?.ServerTypeName ?? "Unknown",
                ServerTypeId = server.ServerTypeNavigation?.Id ?? 0,
                ServerOwnerName = server.OwnerNavigation?.ServerOwnerName ?? "Unknown",
                ServerOwnerId = server.OwnerNavigation?.Id ?? 0,
                Description = server.Description,
                ServerZoneId = server.Zone ?? 0,
                ServerZoneName = server.ZoneNavigation?.ZoneName ?? "Unknown",
                IsActive = server.IsActive
            };
        }


        // دالة البحث الجديدة
        //public async Task<IEnumerable<VServerViewDto>> SearchAsync(TblServer criteria1, ServerSearchCriteriaDto criteria)
        //{
        //    var servers = await _repository.SearchAsync(criteria);
        //    return servers.Select(server => MapToViewDto(server));
        //}

        //ashfaque new search method
        public async Task<IEnumerable<VServerViewDto>> SearchAsync(ServerSearchCriteriaDto criteria)
        {
            var entities = await _repository.SearchAsync(criteria);
            return entities.Select(entity => MapToViewDto(entity))
                           .Where(dto => dto != null)
                           .ToList();
        }


        //ashfaque new search method

        //private VServerViewDto MapToViewDto(TblServer server)
        //{
        //    return new VServerViewDto
        //    {
        //        Id = server.Id,
        //        ServerName = server.ServerName,
        //        ServerIP = server.ServerIP,
        //        ServerOSName = server.ServerOSNavigation?.ServerOSName ?? "Unknown",
        //        ServerOSId = server.ServerOSNavigation?.Id ?? 0,
        //        ServerOSVerName = server.OSVersionNavigation?.ServerOSVerName ?? "Unknown",
        //        ServerOSVerId = server.OSVersionNavigation?.Id ?? 0,
        //        ServerEnvName = server.ServerEnvNavigation?.ServerEnvName ?? "Unknown",
        //        ServerEnvId = server.ServerEnvNavigation?.Id ?? 0,
        //        ServerTypeName = server.ServerTypeNavigation?.ServerTypeName ?? "Unknown",
        //        ServerTypeId = server.ServerTypeNavigation?.Id ?? 0,
        //        ServerOwnerName = server.OwnerNavigation?.ServerOwnerName ?? "Unknown",
        //        ServerOwnerId = server.OwnerNavigation?.Id ?? 0,
        //        Description = server.Description,
        //        IsActive = server.IsActive ? "1" : "0"
        //    };
        //}
    }
}
