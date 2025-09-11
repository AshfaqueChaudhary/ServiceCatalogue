using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.DataAccess.Repository.ServerOwnerRepo;
using ServiceCatalogue.Shared.Response;
using Microsoft.AspNetCore.Http;

namespace ServiceCatalogue.Business.Services.ServerOwnerServices
{

    /// <summary>
    /// تنفيذ الخدمة الذي يحتوي على منطق الأعمال الخاص بـ Server Owner.
    /// يعتمد على التجريد عبر حقن الـ Repository.
    /// </summary>
    public class ServerOwnerService : IServerOwnerService
    {
        private readonly IServerOwnerRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ServerOwnerService(IServerOwnerRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        public async Task CreateAsync(ServerOwnerCreateDto dto)
        {
            try
            {
                // جلب UserName من التوكن
                var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new InvalidOperationException("Unable to retrieve UserName from authentication token.");

                // التحقق الأساسي
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto), "ServerOwnerCreateDto cannot be null.");
                if (string.IsNullOrWhiteSpace(dto.ServerOwnerName))
                    throw new ArgumentException("Server Owner Name is required.");

                // تحقق من التفرد
                var serverExists = await _repository.GetByNameAsync(dto.ServerOwnerName) != null;
                if (serverExists)
                    throw new ArgumentException($"Server Owner with Name '{dto.ServerOwnerName}' already exists.");

                // تحويل DTO إلى كيان
                var entity = new TblServerOwner
                {
                    ServerOwnerName = dto.ServerOwnerName,
                    IsActive = dto.IsActive,
                    CreatedBy = userName, // تسجيل UserName من التوكن
                    CreatedDate = DateTime.UtcNow
                };

                await _repository.AddAsync(entity);
            }
            catch (ArgumentException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the Server Owner.", ex);
            }
        }

        public async Task UpdateAsync(ServerOwnerUpdateDto dto)
        {
            try
            {
                // جلب UserName من التوكن
                var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(userName))
                    throw new InvalidOperationException("Unable to retrieve UserName from authentication token.");

                // التحقق الأساسي
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto), "ServerOwnerUpdateDto cannot be null.");
                if (string.IsNullOrWhiteSpace(dto.ServerOwnerName))
                    throw new ArgumentException("Server Owner Name is required.");

                // جلب الكيان الحالي
                var entity = await _repository.GetByIdAsync(dto.Id);
                if (entity == null)
                    throw new KeyNotFoundException("العنصر غير موجود");

                // التحقق من التفرد فقط إذا تغير الاسم
                bool isNameChanging = !string.Equals(entity.ServerOwnerName, dto.ServerOwnerName, StringComparison.OrdinalIgnoreCase);
                if (isNameChanging)
                {
                    var serverExists = await _repository.GetByNameAsync(dto.ServerOwnerName) != null;
                    if (serverExists)
                        throw new ArgumentException($"Server Owner with Name '{dto.ServerOwnerName}' already exists.");
                }

                // تحديث البيانات
                entity.ServerOwnerName = dto.ServerOwnerName;
                entity.IsActive = dto.IsActive;
                entity.LastUpdatedUser = userName; // تسجيل UserName من التوكن
                entity.LastUpdatedDate = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
            catch (ArgumentException ex)
            {
                throw;
            }
            catch (KeyNotFoundException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the Server Owner.", ex);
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
                return Results.Fail($"An error occurred while deleting the server owner: {ex.Message}");
            }
        }
        public async Task<ServerOwnerReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            // تحويل الكيان إلى DTO للقراءة
            return new ServerOwnerReadDto
            {
                Id = entity.Id,
                ServerOwnerName = entity.ServerOwnerName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                LastUpdatedDate = entity.LastUpdatedDate,
                LastUpdatedUser = entity.LastUpdatedUser
            };
        }

        public async Task<IEnumerable<ServerOwnerReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(e => new ServerOwnerReadDto
            {
                Id = e.Id,
                ServerOwnerName = e.ServerOwnerName,
                IsActive = e.IsActive,
                CreatedDate = e.CreatedDate,
                CreatedBy = e.CreatedBy,
                LastUpdatedDate = e.LastUpdatedDate,
                LastUpdatedUser = e.LastUpdatedUser
            });
        }

        public async Task<IEnumerable<ServerOwnerReadDto>> GetByNameOrKeywordAsync(string keyword)
        {
            var entities = await _repository.GetByNameOrKeywordAsync(keyword);
            return entities.Select(e => new ServerOwnerReadDto
            {
                Id = e.Id,
                ServerOwnerName = e.ServerOwnerName,
                IsActive = e.IsActive,
                CreatedDate = e.CreatedDate,
                CreatedBy = e.CreatedBy,
                LastUpdatedDate = e.LastUpdatedDate,
                LastUpdatedUser = e.LastUpdatedUser
            });
        }

        public async Task<int> GetCountAsync()
        {
            return await _repository.GetCountAsync();
        }
        public async Task<int> GetCountssAsync()
        {
            return await _repository.GetCountsAsync();
        }
    }
}
