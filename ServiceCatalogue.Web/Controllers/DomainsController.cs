using ServiceCatalogue.Business.Dtos.DomainDtos;
using ServiceCatalogue.Web.Models.Dtos.Domain;
using ServiceCatalogue.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Controllers
{
    public class DomainsController : Controller
    {
        private readonly DomainsService _domainsService;

        public DomainsController(DomainsService domainsService)
        {
            _domainsService = domainsService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                // Get all application types
                var appTypes = await _domainsService.GetAllAppsAsync();

                // Get all servers
                var servers = await _domainsService.GetAllServersAsync();

                var viewModal = new DomainVM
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
        public async Task<IActionResult> GetAllDomains()
        {
            var lstDomains = await _domainsService.GetAllDomainsAsync();
            return Ok(lstDomains);
        }
        [HttpGet]
        public async Task<IActionResult> GetDomainCount()
        {
            var count = await _domainsService.GetDomainsCountAsync();
            return Ok(count);
        }

        [HttpGet]
        public async Task<IActionResult> GetDomainById(int id)
        {
            var domain = await _domainsService.GetDomainByIdAsync(id);
            return Ok(domain);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateDomain([FromBody] DomainCreateDto domainData)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest(ModelState);
        //        }
        //        else
        //        {
        //            await _domainsService.CreateDomainAsync(domainData);
        //            return Ok(domainData);
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }


        //}

        [HttpPost]
        public async Task<IActionResult> CreateDomain([FromBody] DomainCreateDto domainData)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _domainsService.CreateDomainAsync(domainData);
            return Ok(domainData);
        }



        [HttpPut]
        public async Task<IActionResult> UpdateDomain([FromBody] DomainUpdateDto domainData)
        {
            await _domainsService.UpdateDomainAsync(domainData);
            return Ok(domainData);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteDomain(int id)
        {
            try
            {
                await _domainsService.DeleteDomainAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }

        }

        [HttpGet]
        public async Task<IActionResult> SearchDomains(
        string domainName = null,
        string description = null,
        int? serverId = null,
        int? applicationId = null,
        bool? isActive = null)
        {
            try
            {
                var result = await _domainsService.SearchDomainsAsync(
                    domainName, description, serverId, applicationId, isActive);

                var resultList = result?.ToList() ?? new List<DomainReadDto>();

                return Ok(new
                {
                    success = true,
                    data = resultList,
                    message = resultList.Any()
                        ? $"Found {resultList.Count} domain(s) matching your search criteria"
                        : "No domains found matching your search criteria"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "You are not authorized to perform this search",
                    data = new List<DomainReadDto>()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while searching domains. Please try again later.",
                    data = new List<DomainReadDto>(),
                    error = ex.Message
                });
            }
        }
    }
}
