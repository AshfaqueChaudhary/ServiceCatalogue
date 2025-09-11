using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Business.Services.AccountServices;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountsController> _logger;

        public AccountsController(IAccountService accountService, ILogger<AccountsController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        /// <summary>
        /// إضافة حساب جديد
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] AccountCreateDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "بيانات الحساب غير صحيحة." });
            }

            try
            {
                // إضافة الحساب الجديد
                await _accountService.AddAsync(dto);

                // جلب الحساب المُضاف
                var createdAccount = await _accountService.GetByNameAsync(dto.Name);
                if (createdAccount == null)
                {
                    return NotFound(new { message = "لم يتم العثور على الحساب بعد إنشائه." });
                }

                // التحقق من CreatedBy
                if (string.IsNullOrWhiteSpace(createdAccount.CreatedBy))
                {
                    _logger.LogWarning("CreatedBy is null for account ID: {Id}", createdAccount.Id);
                }

                // إرجاع الحساب مع حالة 201 Created
                return CreatedAtAction(
                    nameof(GetAccountById),
                    routeValues: new { id = createdAccount.Id },
                    value: createdAccount
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "حدث خطأ أثناء إضافة الحساب.",
                    error = ex.Message
                });
            }
        }
        /// <summary>
        /// تحديث بيانات الحساب
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] AccountUpdateDto dto)
        {
            if (dto == null)
                return BadRequest("بيانات الحساب غير صحيحة.");

            try
            {
                await _accountService.UpdateAsync(dto);
                return Ok(new { message = "تم تحديث الحساب بنجاح." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث الحساب.", error = ex.Message });
            }
        }

        /// <summary>
        /// حذف الحساب بواسطة ID
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { Error = "The ID is invalid." });

            var result = await _accountService.DeleteAsync(id);

            if (result.IsSuccess)
            {
                return NoContent(); // 204 No Content for successful deletion
            }

            // If the account does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { Error = "The account does not exist." });
            }

            // If the account is referenced in other tables
            if (result.Message.Contains("referenced in"))
            {
                // Translate table names to English (already in English, so no change needed)
                string translatedMessage = result.Message
                    .Replace("ConfigurationSettings", "Configuration Settings")
                    .Replace("Applications", "Applications")
                    .Replace("Cannot delete the account because it is referenced in the", "Cannot delete the account because it is referenced in the")
                    .Replace("table", "table")
                    .Replace("tables", "tables");

                return Conflict(new { Error = translatedMessage });
            }

            // For any other error (e.g., database issue)
            _logger.LogError("An error occurred while deleting the account with ID {Id}: {Message}", id, result.Message);
            return StatusCode(500, new { Error = "An error occurred while deleting the account: " + result.Message });
        }

        /// <summary>
        /// جلب الحساب بواسطة ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAccountById(int id)
        {
            if (id <= 0)
                return BadRequest("المعرف غير صالح.");

            try
            {
                var account = await _accountService.GetByIdAsync(id);
                return account != null ? Ok(account) : NotFound(new { message = "لم يتم العثور على الحساب." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الحساب.", error = ex.Message });
            }
        }

        /// <summary>
        /// جلب الحساب بواسطة الاسم
        /// </summary>
        [HttpGet("by-name")]
        public async Task<IActionResult> GetAccountByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("يجب إدخال اسم الحساب.");

            try
            {
                var account = await _accountService.GetByNameAsync(name);
                return account != null ? Ok(account) : NotFound(new { message = "لم يتم العثور على الحساب." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الحساب.", error = ex.Message });
            }
        }

        /// <summary>
        /// جلب جميع الحسابات
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            try
            {
                var accounts = await _accountService.GetAllAsync();
                return Ok(accounts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الحسابات.", error = ex.Message });
            }
        }

        /// <summary>
        /// البحث عن الحسابات بواسطة كلمة مفتاحية
        /// </summary>
        [HttpGet("searchByKey")]
        public async Task<IActionResult> SearchAccounts([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest("يجب إدخال كلمة مفتاحية للبحث.");

            try
            {
                var accounts = await _accountService.SearchByKeywordAsync(keyword);
                return accounts.Any() ? Ok(accounts) : NotFound(new { message = "لم يتم العثور على حسابات مطابقة." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء البحث عن الحسابات.", error = ex.Message });
            }
        }

        /// <summary>
        /// جلب عدد الحسابات
        /// </summary>
        [HttpGet("count")]
        public async Task<IActionResult> GetAccountsCount()
        {
            try
            {
                var count = await _accountService.GetCountsAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب عدد الحسابات.", error = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchAccounts(
        [FromQuery] string name = null,
        [FromQuery] string description = null,
        [FromQuery] int? serverId = null,
        [FromQuery] int? applicationId = null,
        [FromQuery] bool? isActive = null)
        {
            try
            {
                var criteria = new AccountSearchCriteriaDto
                {
                    Name = name,
                    Description = description,
                    ServerId = serverId,
                    ApplicationId = applicationId,
                    IsActive = isActive
                };

                var result = await _accountService.SearchAsync(criteria);
                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching accounts");
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching accounts.",
                    error = ex.Message
                });
            }
        }
    }
}
