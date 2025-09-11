using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Business.Services.ServersServices;
using ServiceCatalogue.Shared.Search;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ServiceCatalogue.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VServerController : ControllerBase
    {
        private readonly IVServerService _service;

        public VServerController(IVServerService service)
        {
            _service = service;
        }


        [HttpGet("{name}")]
        public async Task<ActionResult<TblServer>> GetByName(string name)
        {
            var server = await _service.GetByNameAsync(name);
            if (server == null) return NotFound();
            return Ok(server);
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetCount()
        {
            var count = await _service.GetCountsAsync();
            return Ok(count);
        }
        [HttpGet("by-id/{id}")]
        public async Task<ActionResult<TblServer>> GetByIdAsync(int id)
        {
            var server = await _service.GetByIdAsync(id);
            if (server == null) return NotFound();
            return Ok(server);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VServerViewDto>>> GetAll()
        {
            var servers = await _service.GetAllAsync();
            return Ok(servers);
        }

        [HttpPost]
        public async Task<ActionResult<TblServer>> Create([FromBody] VServerCreateDto dto, int currentUserId)
        {
            var server = await _service.CreateAsync(dto, currentUserId);
            return CreatedAtAction(nameof(GetByName), new { name = server.ServerName }, server);
        }

        [HttpPut]
        public async Task<ActionResult<TblServer>> Update([FromBody] VServerUpdateDto dto, int currentUserId)
        {
            var updatedServer = await _service.UpdateAsync(dto, currentUserId);
            return Ok(updatedServer);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (result.IsSuccess)
            {
                return NoContent(); // 204 No Content for successful deletion
            }

            // If the server does not exist
            if (result.Message.Contains("does not exist"))
            {
                return NotFound(new { error = result.Message });
            }

            // If the server is referenced in another table
            if (result.Message.Contains("referenced in"))
            {
                return Conflict(new { error = result.Message }); // 409 Conflict
            }

            // For any other error (e.g., database error)
            return StatusCode(500, new { error = result.Message });
        }
        //[HttpGet("search")]
        //public async Task<IActionResult> SearchServers(
        //     [FromQuery] string serverName = null,
        //     [FromQuery] string serverIP = null,
        //     [FromQuery] int? serverType = null,
        //     [FromQuery] int? owner = null,
        //     [FromQuery] int? serverOS = null,
        //     [FromQuery] int? osVersion = null,
        //     [FromQuery] int? serverEnv = null,
        //     [FromQuery] string description = null,
        //     [FromQuery] bool? isActive = null)
        //{
        //    try
        //    {
        //        var criteria = new ServerSearchCriteriaDto
        //        {
        //            ServerName = serverName,
        //            ServerIP = serverIP,
        //            ServerType = serverType,
        //            Owner = owner,
        //            ServerOS = serverOS,
        //            OSVersion = osVersion,
        //            ServerEnv = serverEnv,
        //            Description = description,
        //            IsActive = isActive
        //        };

        //        var result = await _service.SearchAsync(criteria);

        //        return Ok(new
        //        {
        //            success = true,
        //            data = result
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "An error occurred while searching servers.",
        //            error = ex.Message
        //        });
        //    }

        //new method
        [HttpGet("search")]
        public async Task<IActionResult> SearchServers(
        [FromQuery] string serverName = null,
        [FromQuery] string serverIP = null,
        [FromQuery] int? serverOSId = null,
        [FromQuery] int? serverOSVerId = null,
        [FromQuery] int? serverEnvId = null,
        [FromQuery] int? serverTypeId = null,
        [FromQuery] int? serverOwnerId = null,
        [FromQuery] int? serverZoneId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string description = null,
        [FromQuery] string osName = null,
        [FromQuery] string ownerName = null,
        [FromQuery] string envName = null,
        [FromQuery] string typeName = null)
        {
            try
            {
                var criteria = new ServerSearchCriteriaDto
                {
                    ServerName = serverName,
                    ServerIP = serverIP,
                    ServerOSId = serverOSId,
                    ServerOSVerId = serverOSVerId,
                    ServerEnvId = serverEnvId,
                    ServerTypeId = serverTypeId,
                    ServerOwnerId = serverOwnerId,
                    ServerZoneId = serverZoneId,
                    IsActive = isActive,
                    Description = description,
                    OSName = osName,
                    OwnerName = ownerName,
                    EnvName = envName,
                    TypeName = typeName
                };

                var result = await _service.SearchAsync(criteria);
                var resultList = result?.ToList() ?? new List<VServerViewDto>();

                if (resultList.Any())
                {
                    return Ok(new
                    {
                        isSuccess = true,
                        data = resultList,
                        message = $"Found {resultList.Count} server(s) matching your search criteria",
                        statusCode = 200
                    });
                }
                else
                {
                    return Ok(new
                    {
                        isSuccess = true,
                        data = resultList,
                        message = "No servers found matching your search criteria",
                        statusCode = 200
                    });
                }
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new
                {
                    isSuccess = false,
                    data = new List<VServerViewDto>(),
                    message = $"Invalid search criteria: {argEx.Message}",
                    statusCode = 400
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    isSuccess = false,
                    data = new List<VServerViewDto>(),
                    message = "An error occurred while searching servers. Please try again later.",
                    statusCode = 500
                });
            }
        }

    }

}