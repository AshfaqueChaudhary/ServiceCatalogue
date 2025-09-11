using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Business.Services.AccountServices;
using ServiceCatalogue.DataAccess.Repository.AccountRepo;
using ServiceCatalogue.DataAccess.Repository.ApplicationRepo;
using ServiceCatalogue.DataAccess.Repository.ServersServices;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ServiceCatalogue.Business.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IServerRepository _serverRepo;
        private readonly IApplicationRepository _appRepo;
        private readonly ILogger<AccountService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor; // Ensure this is injected



        public AccountService(IAccountRepository accountRepo, IServerRepository serverRepo, IApplicationRepository appRepo, ILogger<AccountService> logger, IHttpContextAccessor httpContext)
        {
            _accountRepo = accountRepo;
            _serverRepo = serverRepo;
            _appRepo = appRepo;
            _logger = logger;
            _httpContextAccessor = httpContext;
        }
        public async Task AddAsync(AccountCreateDto dto)
        {
            try
            {
                _logger.LogInformation("Attempting to add account with Name: {Name}", dto.Name);

                // التحقق من وجود السيرفر
                var serverExists = await _serverRepo.GetByIdAsync(dto.ServerId) != null;
                if (!serverExists)
                {
                    _logger.LogWarning("Server with Id {ServerId} does not exist.", dto.ServerId);
                    throw new ArgumentException($"Server with Id {dto.ServerId} does not exist.");
                }

                // التحقق من عدم تكرار اسم الحساب
                var userExists = await _accountRepo.GetByNameAsync(dto.Name) != null;
                if (userExists)
                {
                    _logger.LogWarning("Account with Name {Name} already exists.", dto.Name);
                    throw new ArgumentException($"Account with Name {dto.Name} already exists.");
                }

                // التحقق من وجود التطبيق لو تم توفيره
                if (dto.ApplicationId.HasValue)
                {
                    var appExists = await _appRepo.GetByIdAsync(dto.ApplicationId.Value) != null;
                    if (!appExists)
                    {
                        _logger.LogWarning("Application with Id {ApplicationId} does not exist.", dto.ApplicationId);
                        throw new ArgumentException($"Application with Id {dto.ApplicationId} does not exist.");
                    }

                    var appInUse = await _accountRepo.AnyAsync(a => a.ApplicationId == dto.ApplicationId.Value);
                    if (appInUse)
                    {
                        _logger.LogWarning("Application with Id {ApplicationId} is already assigned.", dto.ApplicationId);
                        throw new ArgumentException($"Application with Id {dto.ApplicationId} is already assigned to another account.");
                    }
                }

                // التحقق من أن اسم الحساب ليس فارغًا
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    _logger.LogWarning("Account Name is empty.");
                    throw new ArgumentException("Account Name is required.");
                }

                // جلب اسم المستخدم من التوكن
                string userName = GetCurrentUserName();
                _logger.LogInformation("Retrieved userName from token: {UserName}", userName);
                if (string.IsNullOrWhiteSpace(userName))
                {
                    _logger.LogError("Failed to retrieve user name from token.");
                    throw new InvalidOperationException("Unable to retrieve user name from token.");
                }

                // إنشاء كيان الحساب
                var account = new TtblAccount
                {
                    Name = dto.Name.Trim(),
                    Password = dto.Password,
                    Description = dto.Description,
                    IsActive = dto.IsActive,
                    ServerId = dto.ServerId,
                    ApplicationId = dto.ApplicationId,
                    CreatedBy = userName,
                    CreatedAt = DateTime.UtcNow
                };

                // إضافة الحساب إلى قاعدة البيانات
                var addedAccount = await _accountRepo.AddAsync(account);
                _logger.LogInformation("Successfully added account with ID: {Id}, CreatedBy: {CreatedBy}", addedAccount.Id, addedAccount.CreatedBy);

                // التحقق من أن CreatedBy تم تعيينه
                if (string.IsNullOrWhiteSpace(addedAccount.CreatedBy))
                {
                    _logger.LogError("CreatedBy is null or empty for account ID: {Id}", addedAccount.Id);
                    throw new InvalidOperationException("Failed to set CreatedBy for the account.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding account with Name: {Name}", dto.Name);
                throw;
            }
        }


        public async Task UpdateAsync(AccountUpdateDto dto)
        {
            // 1. التحقق الأولي من البيانات
            if (dto.Name == null)
            {
                throw new ArgumentException("Account Name is required.");
            }

            // 2. جلب الحساب الحالي
            var account = await _accountRepo.GetByIdAsync(dto.Id);
            if (account == null)
            {
                _logger.LogWarning("Attempted to update non-existent or deleted account with ID {AccountId}", dto.Id);
                throw new ArgumentException($"Account with Id {dto.Id} not found.");
            }

            // 3. التحقق من وجود السيرفر
            var serverExists = await _serverRepo.GetByIdAsync(dto.ServerId) != null;
            if (!serverExists)
            {
                throw new ArgumentException($"Server with Id {dto.ServerId} does not exist.");
            }

            // 4. التحقق من تفرد الاسم فقط إذا تغير الاسم
            bool nameIsChanging = !string.Equals(account.Name?.Trim(), dto.Name?.Trim(), StringComparison.OrdinalIgnoreCase);
            if (nameIsChanging)
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                {
                    throw new ArgumentException("Account Name cannot be empty.");
                }

                var conflictingAccount = await _accountRepo.GetByNameAsync(dto.Name.Trim());
                if (conflictingAccount != null && conflictingAccount.Id != account.Id)
                {
                    throw new ArgumentException($"Account name '{dto.Name}' is already in use by another account (ID: {conflictingAccount.Id}).");
                }
            }

            // 5. التحقق من التطبيق (Application) إذا تم تحديده
            if (dto.ApplicationId.HasValue)
            {
                var appExists = await _appRepo.GetByIdAsync(dto.ApplicationId.Value) != null;
                if (!appExists)
                {
                    throw new ArgumentException($"Application with Id {dto.ApplicationId} does not exist.");
                }

                var appInUse = await _accountRepo.AnyAsync(a => a.ApplicationId == dto.ApplicationId.Value && a.Id != dto.Id);
                if (appInUse)
                {
                    throw new ArgumentException($"Application with Id {dto.ApplicationId} is already assigned to another account.");
                }
            }

            // 6. تطبيق التغييرات على الكائن `account`
            account.Name = dto.Name.Trim();
            account.Password = dto.Password; // ** يجب تشفير كلمة المرور! **
            account.Description = dto.Description;
            account.IsActive = dto.IsActive;
            account.ServerId = dto.ServerId;
            account.ApplicationId = dto.ApplicationId;

            // 7. تعيين حقول التدقيق للتحديث
            account.UpdatedAt = DateTime.UtcNow;
            account.UpdatedBy = GetCurrentUserName(); // دالة لجلب معرف المستخدم الحالي

            // 8. حفظ التغييرات مع التعامل مع الأخطاء
            try
            {
                await _accountRepo.UpdateAsync(account);
                _logger.LogInformation("Account {AccountId} updated by user {UserId}", account.Id, account.UpdatedBy);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency error updating account {AccountId}.", dto.Id);
                throw new Exception("Data conflict occurred. Please refresh and try again.", ex);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error updating account {AccountId}.", dto.Id);
                throw new Exception("An error occurred while saving account data.", ex);
            }
        }

        public async Task<Results> DeleteAsync(int id)
        {
            return await _accountRepo.DeleteAsync(id);
        }
        public async Task<AccountReadDto> GetByIdAsync(int id)
        {
            var account = await _accountRepo.GetByIdAsync(id);
            if (account == null)
            {
                throw new ArgumentException($"Account with Id {id} not found.");
            }

            return new AccountReadDto
            {
                Id = account.Id,
                Name = account.Name,
                Password = account.Password,
                Description = account.Description,
                IsActive = account.IsActive,
                ServerId = account.ServerId,
                ServerName = account.Server.ServerName,
                ApplicationId = account.ApplicationId,
                ApplicationName = account.Application?.AppName
            };
        }
        public async Task<AccountReadDto> GetByNameAsync(string name)
        {
            var account = await _accountRepo.GetByNameAsync(name);
            if (account == null)
            {
                throw new ArgumentException($"Account with Name {name} not found.");
            }

            return new AccountReadDto
            {
                Id = account.Id,
                Name = account.Name,
                Password = account.Password,
                Description = account.Description,
                IsActive = account.IsActive,
                ServerId = account.ServerId,
                ServerName = account.Server.ServerName,
                ApplicationId = account.ApplicationId,
                ApplicationName = account.Application?.AppName
            };
        }
        public async Task<int> GetCountAsync()
        {
            return await _accountRepo.GetCountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _accountRepo.GetCountsAsync();
        }
        public async Task<IEnumerable<AccountReadDto>> GetAllAsync()
        {
            var accounts = await _accountRepo.GetAllAsync();
            return accounts.Select(account => new AccountReadDto
            {
                Id = account.Id,
                Name = account.Name,
                Password = account.Password,
                Description = account.Description,
                IsActive = account.IsActive,
                ServerId = account.ServerId,
                ServerName = account.Server.ServerName,
                ApplicationId = account.ApplicationId,
                ApplicationName = account.Application?.AppName
            }).ToList();
        }

        public async Task<IEnumerable<AccountReadDto>> SearchByKeywordAsync(string keyword)
        {
            var accounts = await _accountRepo.SearchAsyncByKey(a =>
                a.Name.Contains(keyword) ||
                a.Description.Contains(keyword) ||
                a.Server.ServerName.Contains(keyword) ||
                (a.Application != null && a.Application.AppName.Contains(keyword))
            );

            return accounts.Select(account => new AccountReadDto
            {
                Id = account.Id,
                Name = account.Name,
                Password = account.Password,
                Description = account.Description,
                IsActive = account.IsActive,
                ServerId = account.ServerId,
                ServerName = account.Server.ServerName,
                ApplicationId = account.ApplicationId,
                ApplicationName = account.Application?.AppName
            }).ToList();
        }

        private string GetCurrentUserName() // تم تغيير اسم الدالة ليعكس الغرض بشكل أفضل
        {
            var user = _httpContextAccessor.HttpContext?.User;

            // التحقق من وجود كائن المستخدم أساساً
            if (user == null)
            {
                _logger.LogError("HttpContext or User object is null. Cannot retrieve claims.");
                throw new InvalidOperationException("Unable to access user context.");
            }

            string userName = null;
            string foundClaimSource = null; // لتسجيل مصدر الـ Claim الذي تم إيجاده

            // 1. البحث عن ClaimTypes.Name
            userName = user.FindFirst(ClaimTypes.Name)?.Value;
            if (!string.IsNullOrWhiteSpace(userName))
            {
                foundClaimSource = ClaimTypes.Name;
            }

            // 2. إذا لم يتم العثور عليه، البحث عن "preferred_username"
            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = user.FindFirst("preferred_username")?.Value;
                if (!string.IsNullOrWhiteSpace(userName))
                {
                    foundClaimSource = "preferred_username";
                }
            }

            // 3. إذا لم يتم العثور عليه، البحث عن "unique_name"
            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = user.FindFirst("unique_name")?.Value;
                if (!string.IsNullOrWhiteSpace(userName))
                {
                    foundClaimSource = "unique_name";
                }
            }

            // 4. (اختياري) إذا لم يتم العثور عليه، البحث عن ClaimTypes.Email (إذا كان مناسبًا لنظامك)
            // if (string.IsNullOrWhiteSpace(userName))
            // {
            //     userName = user.FindFirst(ClaimTypes.Email)?.Value;
            //     if (!string.IsNullOrWhiteSpace(userName)) {
            //         foundClaimSource = ClaimTypes.Email;
            //     }
            // }

            // التحقق النهائي وإلقاء الاستثناء إذا لم يتم العثور على أي اسم مستخدم مناسب
            if (string.IsNullOrWhiteSpace(userName))
            {
                var checkedClaims = $"{ClaimTypes.Name}, preferred_username, unique_name"; // أضف ClaimTypes.Email إذا استخدمته
                _logger.LogError("Could not find a suitable user name claim (checked: {CheckedClaims}) in the token.", checkedClaims);

                // تسجيل كل الـ Claims المتاحة للمساعدة في التشخيص
                _logger.LogDebug("Available claims for the user: {Claims}",
                    user.Claims.Select(c => $"{c.Type}={c.Value}"));

                throw new InvalidOperationException("Unable to retrieve user name from token claims.");
            }

            _logger.LogInformation("Retrieved UserName '{UserName}' from claim '{ClaimSource}'.", userName, foundClaimSource);
            return userName;
        }
        private AccountReadDto MapToReadDto(TtblAccount account)
        {
            // ... (mapping logic as before) ...
            return new AccountReadDto
            {
                Id = account.Id,
                Name = account.Name,
                Password = account.Password, // Kept as requested
                Description = account.Description,
                IsActive = account.IsActive,
                ServerId = account.ServerId,
                ServerName = account.Server?.ServerName ?? "N/A",
                ApplicationId = account.ApplicationId,
                ApplicationName = account.Application?.AppName,
                CreatedAt = account.CreatedAt,
                CreatedBy = account.CreatedBy,
                UpdatedAt = account.UpdatedAt,
                UpdatedBy = account.UpdatedBy
            };
        }

        //public async Task<IEnumerable<AccountReadDto>> SearchAsync(AccountSearchCriteriaDto criteria)
        //{
        //    var accounts = await _accountRepo.SearchAsync(criteria);
        //    return accounts.Select(account => new AccountReadDto
        //    {
        //        Id = account.Id,
        //        Name = account.Name,
        //        Password = account.Password,
        //        Description = account.Description,
        //        IsActive = account.IsActive,
        //        ServerId = account.ServerId,
        //        ServerName = account.Server?.ServerName ?? "N/A",
        //        ApplicationId = account.ApplicationId,
        //        ApplicationName = account.Application?.AppName,
        //        CreatedAt = account.CreatedAt,
        //        CreatedBy = account.CreatedBy,
        //        UpdatedAt = account.UpdatedAt,
        //        UpdatedBy = account.UpdatedBy
        //    }).ToList();
        //}

        public async Task<IEnumerable<AccountReadDto>> SearchAsync(AccountSearchCriteriaDto criteria)
        {
            var accounts = await _accountRepo.SearchAsync(criteria);
            //return accounts.Select(a => a.MapToReadDto(accounts)).ToList();
            return accounts.Select(a => MapToReadDto(a)).ToList();
        }
    }
}