using ServiceCatalogue.Business.Dtos.EmailDtos;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.UnitOfWorks;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services
{


    public class EmailSettingsService : IEmailSettingsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EmailSettingsService> _logger;

        public EmailSettingsService(IUnitOfWork unitOfWork, ILogger<EmailSettingsService> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<bool> EmailNameExistsAsync(string name, int exceptId = 0)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return await _unitOfWork.EmailSettings.AnyAsync(e => e.EmailName != null && e.EmailName.ToLower() == name.ToLower() && e.Id != exceptId);
        }

        public async Task<EmailSettingsReadDto?> AddAsync(EmailSettingsCreateDto dto, string userName)
        {
            _logger.LogInformation("Attempting to create EmailSettings: {EmailName} by user: {User}", dto.EmailName, userName);

            // 1. التحقق من صحة البيانات
            if (string.IsNullOrWhiteSpace(dto.EmailName))
            {
                throw new ArgumentException("Email name is required.");
            }

            // تحقق من تكرار EmailName
            if (await EmailNameExistsAsync(dto.EmailName))
            {
                _logger.LogWarning("Create failed: EmailName '{EmailName}' already exists.", dto.EmailName);
                throw new ArgumentException($"Email name '{dto.EmailName}' already exists.");
            }

            // 2. Manual Mapping: CreateDto -> Entity
            var emailSetting = new EmailSettings
            {
                Emp_No = dto.Emp_No,
                Emp_Name = dto.Emp_Name,
                EmailName = dto.EmailName,
                Status = dto.Status,
                CreatedBy = userName,
                CreatedDate = DateTime.UtcNow,
                ModifiedBy = userName,
                ModifiedDate = DateTime.UtcNow,
                EmailConfigurations = new List<EmailConfiguration>()
            };

            // 3. إضافة الـ EmailConfigurations بناءً على ConfigurationSettingIds
            if (dto.ConfigurationSettingIds != null && dto.ConfigurationSettingIds.Any())
            {
                foreach (var configId in dto.ConfigurationSettingIds)
                {
                    var configExists = await _unitOfWork.ConfigurationSettings.AnyAsync(c => c.Id == configId);
                    if (!configExists)
                    {
                        throw new ArgumentException($"ConfigurationSetting with ID {configId} does not exist.");
                    }
                    var config = await _unitOfWork.ConfigurationSettings.GetByIdAsync(configId);
                    emailSetting.EmailConfigurations.Add(new EmailConfiguration
                    {
                        ConfigurationId = configId,
                        ConfigName = config?.ConfigurationSettingName ?? $"Config_{configId}",
                        CreatedBy = userName,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // 4. إضافة الكيان الرئيسي وحفظ التغييرات
            _unitOfWork.EmailSettings.Add(emailSetting);
            await _unitOfWork.SaveChangesAsync();

            // 5. استرجاع الكيان مع التفاصيل
            var createdEntityWithDetails = await _unitOfWork.EmailSettings.GetByIdWithAllDetailsAsync(emailSetting.Id);
            return MapEntityToReadDto(createdEntityWithDetails);
        }
        public async Task<EmailSettingsReadDto?> UpdateAsync(int id, EmailSettingsUpdateDto dto, string userName)
        {
            _logger.LogInformation("Attempting to update EmailSettings ID: {Id} by user: {User}", id, userName);

            // 1. جلب الكيان الحالي *مع الروابط الحالية*
            var emailSetting = await _unitOfWork.EmailSettings.GetByIdWithConfigurationsAsync(id);
            if (emailSetting == null)
            {
                _logger.LogWarning("Update failed: EmailSettings ID: {Id} not found for user: {User}", id, userName);
                throw new KeyNotFoundException($"EmailSettings with ID {id} not found.");
            }

            // 2. التحقق من الاسم الفريد إذا تغير
            if (!string.IsNullOrWhiteSpace(dto.EmailName) &&
                !dto.EmailName.Equals(emailSetting.EmailName, StringComparison.OrdinalIgnoreCase) &&
                await EmailNameExistsAsync(dto.EmailName, id))
            {
                _logger.LogWarning("Update failed for ID {Id}: EmailName '{EmailName}' already exists for user: {User}", id, dto.EmailName, userName);
                throw new ArgumentException($"Email name '{dto.EmailName}' already exists.");
            }

            // 3. التحقق من وجود ConfigurationSettingIds الجديدة إذا تم توفيرها
            if (dto.ConfigurationSettingIds != null && dto.ConfigurationSettingIds.Any())
            {
                foreach (var configId in dto.ConfigurationSettingIds)
                {
                    if (configId > 0)
                    {
                        bool configExists = await _unitOfWork.ConfigurationSettings.ExistsAsync(configId);
                        if (!configExists)
                        {
                            _logger.LogWarning("Update failed for ID {Id}: Selected ConfigurationSettingId {ConfigId} not found for user: {User}", id, configId, userName);
                            throw new KeyNotFoundException($"The selected Configuration Setting (ID: {configId}) does not exist.");
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Update failed for ID {Id}: Invalid ConfigurationSettingId {ConfigId} provided.", id, configId);
                        throw new ArgumentException($"Invalid ConfigurationSettingId {configId}.");
                    }
                }
                _logger.LogInformation("Selected ConfigurationSettingIds {ConfigIds} verified for update.", string.Join(", ", dto.ConfigurationSettingIds));
            }

            // 4. Manual Mapping: UpdateDto -> Existing Entity (Basic Fields)
            emailSetting.Emp_No = dto.Emp_No;
            emailSetting.Emp_Name = dto.Emp_Name;
            emailSetting.EmailName = dto.EmailName;
            emailSetting.Status = dto.Status;
            emailSetting.ModifiedBy = userName;
            emailSetting.ModifiedDate = DateTime.UtcNow;

            // 5. *** إدارة الروابط (منطق الاستبدال) ***
            var currentLinks = emailSetting.EmailConfigurations.ToList(); // نسخة للعمل عليها

            // الحالة 1: المستخدم أرسل ConfigurationSettingIds جديدة
            if (dto.ConfigurationSettingIds != null && dto.ConfigurationSettingIds.Any())
            {
                // أ. إزالة جميع الروابط القديمة
                foreach (var oldLink in currentLinks)
                {
                    emailSetting.EmailConfigurations.Remove(oldLink);
                    _logger.LogDebug("Removing old link to ConfigId {OldConfigId} for EmailSettingId {EmailId}", oldLink.ConfigurationId, id);
                }

                // ب. إضافة الروابط الجديدة
                foreach (var configId in dto.ConfigurationSettingIds)
                {
                    var config = await _unitOfWork.ConfigurationSettings.GetByIdAsync(configId);
                    var newLink = new EmailConfiguration
                    {
                        ConfigurationId = configId,
                        ConfigName = config?.ConfigurationSettingName ?? $"Config_{configId}",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userName
                    };
                    emailSetting.EmailConfigurations.Add(newLink);
                    _logger.LogInformation("Adding new link from EmailSettingId {EmailId} to ConfigId {NewConfigId}", id, configId);
                }
            }
            // الحالة 2: المستخدم أرسل قائمة فاضية أو null (يريد إزالة كل الروابط)
            else if (currentLinks.Any())
            {
                _logger.LogInformation("Removing all existing links for EmailSettingId {EmailId} as no configuration was selected.", id);
                foreach (var oldLink in currentLinks)
                {
                    emailSetting.EmailConfigurations.Remove(oldLink);
                }
            }
            // else: لا يوجد اختيار جديد ولا روابط قديمة، لا تغيير

            // 6. حفظ التغييرات (تحديث EmailSetting، إضافة/حذف EmailConfiguration)
            try
            {
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Successfully updated EmailSettings ID: {Id} and its links.", id);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Concurrency conflict during update for EmailSettings ID: {Id} by user: {User}", id, userName);
                throw;
            }

            // 7. استرجاع البيانات المحدثة مع التفاصيل
            var updatedEntity = await _unitOfWork.EmailSettings.GetByIdWithAllDetailsAsync(id);
            return MapEntityToReadDto(updatedEntity);
        }
        // ... (DeleteAsync, GetByIdAsync, GetAllAsync, Counts كما هي) ...
        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete EmailSettings ID: {Id}", id);
            var entity = await _unitOfWork.EmailSettings.GetByIdAsync(id); // GetByIdWithConfigurationsAsync ليس ضرورياً للحذف عادة
            if (entity == null)
            {
                _logger.LogWarning("Delete failed: EmailSettings ID: {Id} not found.", id);
                return false;
            }
            // الحذف المتتالي (Cascade) المُعد في DbContext سيهتم بحذف الروابط في EmailConfiguration
            _unitOfWork.EmailSettings.Delete(entity);
            await _unitOfWork.SaveChangesAsync();
            _logger.LogInformation("Successfully deleted EmailSettings ID: {Id}", id);
            return true;
        }
        public async Task<EmailSettingsReadDto?> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting EmailSettings by ID: {Id}", id);
            // جلب مع الروابط لعرضها في ReadDto
            var entity = await _unitOfWork.EmailSettings.GetByIdWithConfigurationsAsync(id);
            if (entity == null)
            {
                _logger.LogInformation("EmailSettings ID: {Id} not found.", id);
            }
            return MapEntityToReadDto(entity);
        }
        public async Task<IEnumerable<EmailSettingsReadDto>> GetAllAsync()
        {
            _logger.LogDebug("Getting all EmailSettings.");
            var entities = await _unitOfWork.EmailSettings.GetAllWithConfigurationsAsync();
            return entities.Select(e => MapEntityToReadDto(e)!)
                           .Where(dto => dto != null)
                           .ToList();
        }
        public async Task<int> GetEmailsCountAsync() // Active
        {
            return await _unitOfWork.EmailSettings.CountAsync(e => e.Status);
        }
        public async Task<int> GetEmailsCountsAsync() // Total
        {
            return await _unitOfWork.EmailSettings.CountAsync();
        }
        // *** تعديل دالة Mapping لعكس الحقل الجديد في ReadDto ***
        private EmailSettingsReadDto? MapEntityToReadDto(EmailSettings entity)
        {
            if (entity == null) return null;

            return new EmailSettingsReadDto
            {
                Id = entity.Id,
                Emp_No = entity.Emp_No,
                Emp_Name = entity.Emp_Name,
                EmailName = entity.EmailName,
                Status = entity.Status,
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDate = entity.ModifiedDate,

                AssociatedConfigurations = entity.EmailConfigurations
                    .Where(ec => ec.ConfigurationSettings != null &&
                                 ec.ConfigurationSettings.Account != null &&
                                 ec.ConfigurationSettings.Application != null)
                    .Select(ec => new EmailConfigurationReadDto
                    {
                        Id = ec.Id,
                        ConfigurationName = ec.ConfigName,
                        AccountId = ec.ConfigurationSettings.AccountId,
                        AccountName = ec.ConfigurationSettings.Account.Name,
                        ApplicationId = ec.ConfigurationSettings.ApplicationId,
                        ApplicationName = ec.ConfigurationSettings.Application.AppName,
                        SenderEmail = ec.ConfigurationSettings.SenderEmail,
                        CCEmail = ec.ConfigurationSettings.CCEmailId,
                        IsActive = ec.ConfigurationSettings.IsActive,
                        SMTP_Port = ec.ConfigurationSettings.SMTP_Port,
                        SMTP_Server = ec.ConfigurationSettings.SMTP_Server,
                        ToEmail = ec.ConfigurationSettings.ToEmailId,
                        TargetStartTime = ec.ConfigurationSettings.TargetStartTime

                    })
                    .ToList(),

                LinkedConfigurations = entity.EmailConfigurations
                    .Where(ec => ec.ConfigurationSettings != null)
                    .Select(ec => new LinkedConfigurationDto
                    {
                        Id = ec.ConfigurationSettings.Id,
                        Name = ec.ConfigurationSettings.ConfigurationSettingName
                    })
                    .Distinct()
                    .ToList()
            };
        }

        // الدالة الجديدة المطلوبة
        public async Task<EmailSettingsDetailsDto?> GetDetailsByIdAsync(int id)
        {
            _logger.LogDebug("Getting EmailSettings details by ID: {Id}", id);

            // استخدام الدالة المعدلة في الـ Repository التي تجلب كل شيء
            var entity = await _unitOfWork.EmailSettings.GetByIdWithAllDetailsAsync(id);

            if (entity == null)
            {
                _logger.LogInformation("EmailSettings ID: {Id} not found for details.", id);
                return null;
            }

            // Manual Mapping: Entity -> Details DTO
            var detailsDto = new EmailSettingsDetailsDto
            {
                Id = entity.Id,
                Emp_No = entity.Emp_No,
                Emp_Name = entity.Emp_Name,
                EmailName = entity.EmailName,
                Status = entity.Status,
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDate = entity.ModifiedDate,
                // Mapping ConfigurationSettings details
                LinkedConfigurationSettings = entity.EmailConfigurations
                    ?.Select(ec => ec.ConfigurationSettings) // اختيار كيانات ConfigurationSettings
                    ?.Where(cs => cs != null) // التأكد من أن الكيان ليس null
                    ?.Select(cs => new ConfigurationSettingReadDto // تحويل كل كيان ConfigurationSetting إلى DTO
                    {
                        Id = cs.Id,
                        ConfigurationSettingName = cs.ConfigurationSettingName,
                        // ConfigurationValue = cs.ConfigurationValue,
                        IsActive = cs.IsActive
                    })
                    .ToList() ?? new List<ConfigurationSettingReadDto>() // التعامل مع الحالة التي لا يوجد فيها روابط
            };

            _logger.LogInformation("Successfully retrieved details for EmailSettings ID: {Id}", id);
            return detailsDto;
        }


        public async Task<IEnumerable<EmailSettingsReadDto>> SearchAsync(EmailSettingsSearchCriteriaDto criteria)
        {
            _logger.LogDebug("Searching EmailSettings with criteria: {@Criteria}", criteria);

            var entities = await _unitOfWork.EmailSettings.SearchAsync(criteria);
            return entities.Select(e => MapEntityToReadDto(e))
                           .Where(dto => dto != null)
                           .Cast<EmailSettingsReadDto>()
                           .ToList();
        }
    }
}