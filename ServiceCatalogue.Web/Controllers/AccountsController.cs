using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Web.Models.Dtos.Account;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class AccountsController : Controller
    {
        private readonly AccountsService _accountsService;

        public AccountsController(AccountsService accountsService)
        {
            _accountsService = accountsService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                // Get all application types
                var appTypes = await _accountsService.GetAllAppsAsync();

                // Get all servers
                var servers = await _accountsService.GetAllServersAsync();

                var viewModal = new AccountVM
                {
                    ApplicationOptions = appTypes.Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.AppName
                    }),
                    ServerOptions = servers.Select(s => new SelectListItem
                    {
                        Value = s.Id.ToString(),
                        Text = $"{s.ServerName} ({s.ServerIP})"
                    })
                };
                return View(viewModal);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            var lstAccounts = await _accountsService.GetAllAccountsAsync();
            return Ok(lstAccounts);
        }

        [HttpGet]
        public async Task<IActionResult> GetAccountCount()
        {
            var count = await _accountsService.GetAccountsCountAsync();
            return Ok(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetAccountById(int id)
        {
            var account = await _accountsService.GetAccountByIdAsync(id);
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] AccountCreateDto accountData)
        {
            //var newAccount = await _accountsService.CreateAccountAsync(accountData);
            //return Ok(newAccount);

            //test
            //var newAccount = await _accountsService.CreateAccountAsync(accountData);

            //// Check for error message in DTO
            //if (newAccount == null)
            //    return StatusCode(500, new { message = "Unknown error occurred." });

            //if (!string.IsNullOrEmpty(newAccount.Message))
            //    return BadRequest(new { message = newAccount.Message });

            //return Ok(newAccount);

            //test2
            try
            {
                var result = await _accountsService.CreateAccountAsync(accountData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAccount([FromBody] AccountUpdateDto accountData)
        {
            try
            {
                await _accountsService.UpdateAccountAsync(accountData);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAccount(int id)
        {
            try
            {
                await _accountsService.DeleteAccountAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }

        }

        [HttpGet]
        public async Task<IActionResult> SearchAccounts(
            string name = null,
            string description = null,
            int? serverId = null,
            int? applicationId = null,
            bool? isActive = null)
        {
            try
            {
                var result = await _accountsService.SearchAccountsAsync(
                    name, description, serverId, applicationId, isActive);

                var resultList = result?.ToList() ?? new List<AccountReadDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} account(s) matching your search criteria"
                        : "No accounts found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<AccountReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching accounts. Please try again later.",
                    data = new List<AccountReadDto>(),
                    error = ex.Message
                });
            }
        }
    }
}
