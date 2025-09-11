using ServiceCatalogue.Business.Dtos.DomainDtos;
using ServiceCatalogue.Business.Services.DomainServices;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DomainController : ControllerBase
{
    private readonly IDomainService _service;
    private readonly ILogger<DomainController> _logger;



    public DomainController(IDomainService service, ILogger<DomainController> logger)
    {
        _logger = logger;
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DomainCreateDto dto)
    {
        if (!ModelState.IsValid || dto.ServerId == 0)
            return BadRequest("ServerId is required");

        await _service.AddAsync(dto);
        return Ok(dto);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] DomainUpdateDto dto)
    {
        if (!ModelState.IsValid || dto.ServerId == 0)
            return BadRequest("ServerId is required");
        await _service.UpdateAsync(dto);
        return Ok(dto);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { Error = "The ID is invalid." });

        var result = await _service.DeleteAsync(id);

        if (result.IsSuccess)
        {
            return NoContent(); // 204 No Content for successful deletion
        }

        // If the domain does not exist
        if (result.Message.Contains("does not exist"))
        {
            _logger.LogWarning("Domain with ID {Id} does not exist for deletion.", id);
            return NotFound(new { Error = "The domain does not exist." });
        }

        // If the domain is referenced by an application or server
        if (result.Message.Contains("referenced by"))
        {
            // Translate table names to English
            string translatedMessage = result.Message
                .Replace("TblApplication", "Applications")
                .Replace("TblServer", "Servers")
                .Replace("Cannot delete the domain because it is referenced by", "Cannot delete the domain because it is referenced by");

            _logger.LogWarning("Cannot delete domain with ID {Id} because it is referenced by: {Message}", id, translatedMessage);
            return Conflict(new { Error = translatedMessage });
        }

        // For any other error (e.g., database issue)
        _logger.LogError("An error occurred while deleting the domain with ID {Id}: {Message}", id, result.Message);
        return StatusCode(500, new { Error = "An error occurred while deleting the domain: " + result.Message });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var domain = await _service.GetByIdAsync(id);
        if (domain == null) return NotFound();
        return Ok(domain);
    }

    [HttpGet("name/{name}")]
    public async Task<IActionResult> GetByName(string name)
    {
        var domain = await _service.GetByNameAsync(name);
        if (domain == null) return NotFound();
        return Ok(domain);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCount()
    {
        return Ok(await _service.GetDomainsCountsAsync());
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchDomains(
    [FromQuery] string domainName = null,
    [FromQuery] string description = null,
    [FromQuery] int? serverId = null,
    [FromQuery] int? applicationId = null,
    [FromQuery] bool? isActive = null)
    {
        try
        {
            var criteria = new DomainSearchCriteriaDto
            {
                DomainName = domainName,
                Description = description,
                ServerId = serverId,
                ApplicationId = applicationId,
                IsActive = isActive
            };

            var result = await _service.SearchAsync(criteria);
            return Ok(new
            {
                success = true,
                data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching domains");
            return StatusCode(500, new
            {
                success = false,
                message = "An error occurred while searching domains.",
                error = ex.Message
            });
        }
    }
}