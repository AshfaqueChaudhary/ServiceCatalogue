using ServiceCatalogue.Business.Dtos.ConfigurationDtos;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.UnitOfWorks;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services
{

    public class ConfigurationSettingsService : IConfigurationSettingsService
    {
        private readonly IUnitOfWork _unitOfWork; // Use Unit of Work
        private readonly ILogger<ConfigurationSettingsService> _logger; // Use Logger

        // Removed IMapper injection
        public ConfigurationSettingsService(IUnitOfWork unitOfWork, ILogger<ConfigurationSettingsService> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ConfigurationSettingsReadDto?> CreateConfigurationSettingsAsync(ConfigurationSettingsCreateDto dto, string userName)
        {
            _logger.LogInformation("Attempting to create ConfigurationSettings: {Name} by user: {User}", dto.ConfigurationSettingName, userName);

            // 1. تنقية وفحص EmailSetting IDs المرسلة
            var validEmailIds = dto.EmailSettingIds? // ابدأ بالقائمة من DTO
                                   .Where(id => id > 0) // **التعديل: تجاهل IDs غير الصالحة مثل 0 أو الأقل**
                                   .Distinct()        // إزالة التكرارات
                                   .ToList() ?? new List<int>(); // تأكد من الحصول على قائمة (حتى لو كانت فارغة)

            //// 2. التحقق من وجود الـ IDs *فقط إذا كانت هناك IDs صالحة متبقية*
            //if (validEmailIds.Any()) // <-- تحقق من القائمة المصفاة
            //{
            //    _logger.LogInformation("Checking existence for {Count} EmailSetting IDs.", validEmailIds.Count);
            //    bool allExist = await _unitOfWork.EmailSettings.AreAllExistAsync(validEmailIds);
            //    if (!allExist)
            //    {
            //        _logger.LogWarning("Creation failed: One or more valid EmailSetting IDs not found for user: {User}", userName);
            //        // رمي الاستثناء الذي يسبب الخطأ الذي تراه
            //        throw new KeyNotFoundException("One or more provided EmailSetting IDs do not exist.");
            //    }
            //}
            //else
            //{
            //    _logger.LogInformation("No valid EmailSetting IDs provided for linking.");
            //}


            // 3. *** Manual Mapping: CreateDto -> Entity *** (لا تغيير هنا)
            var configSetting = new ConfigurationSettings
            {
                ConfigurationSettingName = dto.ConfigurationSettingName,
                ApplicationId = dto.ApplicationId,
                AccountId = dto.AccountId,
                SenderEmail = dto.SenderEmail,
                SMTP_Server = dto.SMTP_Server,
                SMTP_Port = dto.SMTP_Port,
                ToEmailId = dto.ToEmailId,
                CCEmailId = dto.CCEmailId,
                TargetStartTime = dto.TargetStartTime,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userName,
                EmailConfigurations = new List<EmailConfiguration>()
            };

            // 4. إنشاء سجلات الجدول الوسيط *فقط للـ IDs الصالحة التي تم العثور عليها*
            foreach (var emailId in validEmailIds) // <-- استخدم القائمة المصفاة هنا أيضاً
            {
                configSetting.EmailConfigurations.Add(new EmailConfiguration
                {
                    EmailId = emailId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userName,
                    ConfigName = configSetting.ConfigurationSettingName
                });
            }
            _logger.LogInformation("Prepared {Count} EmailConfiguration links for: {Name}", configSetting.EmailConfigurations.Count, dto.ConfigurationSettingName);


            // 5. إضافة الكيان الرئيسي وحفظ التغييرات (لا تغيير هنا)
            _unitOfWork.ConfigurationSettings.Add(configSetting);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Successfully created ConfigurationSettings with ID: {Id}", configSetting.Id);


            // 6. *** Manual Mapping: Entity -> ReadDto *** (لا تغيير هنا)
            var createdEntityWithDetails = await _unitOfWork.ConfigurationSettings.GetByIdWithDetailsAsync(configSetting.Id);
            return MapEntityToReadDto(createdEntityWithDetails);
        }
        public async Task<ConfigurationSettingsReadDto?> UpdateConfigurationSettingsAsync(int id, ConfigurationSettingsUpdateDto dto, string userName)
        {
            _logger.LogInformation("Attempting to update ConfigurationSettings ID: {Id} by user: {User}", id, userName);

            // Get the existing configuration with its related data
            var configSetting = await _unitOfWork.ConfigurationSettings.GetByIdWithDetailsAsync(id);
            if (configSetting == null)
            {
                _logger.LogWarning("Update failed: ConfigurationSettings ID: {Id} not found for user: {User}", id, userName);
                throw new KeyNotFoundException($"ConfigurationSettings with ID {id} not found.");
            }

            var distinctNewEmailIds = dto.EmailSettingIds?
          .Where(id => id > 0)
          .Distinct()
          .ToList() ?? new List<int>();

            if (distinctNewEmailIds.Any())
            {
                bool allExist = await _unitOfWork.EmailSettings.AreAllExistAsync(distinctNewEmailIds);
                if (!allExist)
                {
                    _logger.LogWarning("Update failed for ID {Id}: One or more EmailSetting IDs not found for user: {User}", id, userName);
                    throw new KeyNotFoundException("One or more provided EmailSetting IDs do not exist.");
                }
            }


            // Manual mapping from DTO to existing entity
            configSetting.ConfigurationSettingName = dto.ConfigurationSettingName;
            configSetting.ApplicationId = dto.ApplicationId;
            configSetting.AccountId = dto.AccountId;
            configSetting.SenderEmail = dto.SenderEmail;
            configSetting.SMTP_Server = dto.SMTP_Server;
            configSetting.SMTP_Port = dto.SMTP_Port;
            configSetting.ToEmailId = dto.ToEmailId;
            configSetting.CCEmailId = dto.CCEmailId;
            configSetting.TargetStartTime = dto.TargetStartTime;
            configSetting.IsActive = dto.IsActive;
            configSetting.UpdatedAt = DateTime.UtcNow;
            configSetting.UpdatedBy = userName;

            // Update the junction table
            UpdateEmailConfigurations(configSetting, distinctNewEmailIds, userName);

            try
            {
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Successfully updated ConfigurationSettings ID: {Id}", id);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Concurrency conflict during update for ConfigurationSettings ID: {Id} by user: {User}", id, userName);
                throw;
            }

            return MapEntityToReadDto(configSetting);
        }

        // Helper method for updating junction table (no AutoMapper dependency)
        private void UpdateEmailConfigurations(ConfigurationSettings configSetting, List<int> newEmailSettingIds, string userName)
        {
            var existingEmailIds = configSetting.EmailConfigurations.Select(ec => ec.EmailId).ToList();
            var configurationsToRemove = configSetting.EmailConfigurations
                                                .Where(ec => !newEmailSettingIds.Contains(ec.EmailId))
                                                .ToList();
            var idsToAdd = newEmailSettingIds.Except(existingEmailIds).ToList();

            if (configurationsToRemove.Any())
            {
                _logger.LogInformation("Removing {Count} EmailConfiguration links for ConfigurationSettings ID: {Id}", configurationsToRemove.Count, configSetting.Id);
                // EF Core tracks removal from collection if the parent entity is tracked
                foreach (var configToRemove in configurationsToRemove)
                {
                    configSetting.EmailConfigurations.Remove(configToRemove);
                }
                // Alternatively, if using DbContext directly or a generic repo:
                // _unitOfWork.Repository<EmailConfiguration>().DeleteRange(configurationsToRemove);
            }

            if (idsToAdd.Any())
            {
                _logger.LogInformation("Adding {Count} EmailConfiguration links for ConfigurationSettings ID: {Id}", idsToAdd.Count, configSetting.Id);
                foreach (var idToAdd in idsToAdd)
                {
                    configSetting.EmailConfigurations.Add(new EmailConfiguration
                    {
                        EmailId = idToAdd,
                        ConfigurationId = configSetting.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userName,
                        ConfigName = configSetting.ConfigurationSettingName
                    });
                }
            }
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("محاولة حذف إعدادات التكوين ذات المعرف: {Id}", id);
                var result = await _unitOfWork.ConfigurationSettings.DeleteAsync(id);
                if (result.IsSuccess)
                {
                    _logger.LogInformation("تم حذف إعدادات التكوين ذات المعرف: {Id} بنجاح", id);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف إعدادات التكوين ذات المعرف {Id}: {Message}", id, ex.Message);
                return Results.Fail($"An error occurred while deleting the configuration settings: {ex.Message}");
            }
        }

        public async Task<ConfigurationSettingsReadDto?> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting ConfigurationSettings by ID: {Id}", id);
            // Fetch WITH details needed for mapping
            var entity = await _unitOfWork.ConfigurationSettings.GetByIdWithDetailsAsync(id);
            if (entity == null)
            {
                _logger.LogInformation("ConfigurationSettings ID: {Id} not found.", id);
                return null;
            }
            return MapEntityToReadDto(entity); // Use helper
        }

        public async Task<IEnumerable<ConfigurationSettingsReadDto>> GetAllAsync()
        {
            _logger.LogDebug("Getting all ConfigurationSettings.");
            // Fetch WITH details needed for mapping
            var entities = await _unitOfWork.ConfigurationSettings.GetAllWithDetailsAsync();
            // Manual mapping for the list
            return entities.Select(entity => MapEntityToReadDto(entity)!) // Use helper, handle potential nulls if needed
                           .Where(dto => dto != null) // Filter out potential nulls if MapEntityToReadDto can return null
                           .ToList();
        }

        public async Task<int> GetConfigurationCountAsync() // Active
        {
            return await _unitOfWork.ConfigurationSettings.CountAsync(c => c.IsActive);
        }

        public async Task<int> GetConfigurationCountsAsync() // Total
        {
            return await _unitOfWork.ConfigurationSettings.CountAsync();
        }


        // *** Manual Mapping Helper: Entity -> ReadDto ***
        //private ConfigurationSettingsReadDto? MapEntityToReadDto(ConfigurationSettings? entity)
        //{
        //    if (entity == null) return null;
        //    return new ConfigurationSettingsReadDto
        //    {
        //        Id = entity.Id,
        //        ConfigurationSettingName = entity.ConfigurationSettingName,
        //        ApplicationId = entity.ApplicationId,
        //        ApplicationName = entity.Application?.AppName,
        //        AccountId = entity.AccountId,
        //        AccountName = entity.Account?.Name,
        //        SenderEmail = entity.SenderEmail,
        //        SMTP_Server = entity.SMTP_Server,
        //        SMTP_Port = entity.SMTP_Port,
        //        ToEmailId = entity.ToEmailId,
        //        CCEmailId = entity.CCEmailId,
        //        TargetStartTime = entity.TargetStartTime,
        //        IsActive = entity.IsActive,
        //        CreatedAt = entity.CreatedAt,
        //        CreatedBy = entity.CreatedBy,
        //        UpdatedAt = entity.UpdatedAt,
        //        UpdatedBy = entity.UpdatedBy,
        //        AssociatedEmailSettingIds = entity.EmailConfigurations?.Select(ec => ec.EmailId).ToList() ?? new List<int>()
        //    };
        //}

        private ConfigurationSettingsReadDto? MapEntityToReadDto(ConfigurationSettings? entity)
        {
            if (entity == null) return null;

            return new ConfigurationSettingsReadDto
            {
                Id = entity.Id,
                ConfigurationSettingName = entity.ConfigurationSettingName,
                ApplicationId = entity.ApplicationId,
                ApplicationName = entity.Application?.AppName,
                AccountId = entity.AccountId,
                AccountName = entity.Account?.Name,
                SenderEmail = entity.SenderEmail,
                SMTP_Server = entity.SMTP_Server,
                SMTP_Port = entity.SMTP_Port,
                ToEmailId = entity.ToEmailId,
                CCEmailId = entity.CCEmailId,
                TargetStartTime = entity.TargetStartTime,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                UpdatedAt = entity.UpdatedAt,
                UpdatedBy = entity.UpdatedBy,
                AssociatedEmailSettingIds = entity.EmailConfigurations?.Select(ec => ec.EmailId).ToList() ?? new List<int>(),
                // Full details of associated EmailSettings
                AssociatedEmailSettings = entity.EmailConfigurations?
                    .Where(ec => ec.EmailSettings != null)
                    .Select(ec => new EmailSettingReadDtoForConfig
                    {
                        Id = ec.EmailSettings.Id,
                        EmailName = ec.EmailSettings.EmailName,
                        Emp_Name = ec.EmailSettings.Emp_Name,
                        Emp_No = ec.EmailSettings.Emp_No,
                        Status = ec.EmailSettings.Status,
                        CreatedBy = ec.EmailSettings.CreatedBy,
                        CreatedDate = ec.EmailSettings.CreatedDate,
                        ModifiedBy = ec.EmailSettings.ModifiedBy,
                        ModifiedDate = ec.EmailSettings.ModifiedDate
                    })
                    .Distinct()
                    .ToList() ?? new List<EmailSettingReadDtoForConfig>()
            };
        }
        public async Task<IEnumerable<ConfigurationSettingsReadDto>> SearchAsync(ConfigurationSettingsSearchCriteriaDto criteria)
        {
            _logger.LogDebug("Searching ConfigurationSettings with criteria");
            var entities = await _unitOfWork.ConfigurationSettings.SearchAsync(criteria);
            return entities.Select(entity => MapEntityToReadDto(entity))
                           .Where(dto => dto != null)
                           .ToList();
        }
    }
}
