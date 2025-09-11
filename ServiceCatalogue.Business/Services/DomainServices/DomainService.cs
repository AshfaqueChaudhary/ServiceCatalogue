using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.DomainDtos;
using ServiceCatalogue.Business.Services.DomainServices;
using ServiceCatalogue.DataAccess.Repository.DomainRepo;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.Extensions.Logging;

public class DomainService : IDomainService
{
    private readonly IDomainRepository _repository;
    private readonly ILogger<DomainService> _logger;
    public DomainService(IDomainRepository repository, ILogger<DomainService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task AddAsync(DomainCreateDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.DomainName))
            {
                throw new ArgumentException("DomainName is required.");
            }
            var DomainExists = await _repository.GetByNameAsync(dto.DomainName) != null;
            if (DomainExists)
            {
                throw new ArgumentException($"Domain with Name {dto.DomainName} already exists.");
            }
            // تحقق من أن ApplicationId موجود في جدول tblApplications إذا كانت تحتوي على قيمة غير 0
            if (dto.ApplicationId.HasValue && dto.ApplicationId.Value != 0)
            {
                var applicationExists = await _repository.ApplicationExistsAsync(dto.ApplicationId.Value);
                if (!applicationExists)
                {
                    throw new ArgumentException("Invalid ApplicationId. The application does not exist.");
                }
            }
            else
            {
                dto.ApplicationId = null; // تعيين ApplicationId إلى null إذا كانت قيمتها 0
            }

            var domain = new TblDomain
            {
                DomainName = dto.DomainName,
                Description = dto.Description,
                IsActive = dto.IsActive,
                ServerId = dto.ServerId,
                ApplicationId = dto.ApplicationId // ممكن تكون null
            };
            await _repository.AddAsync(domain);
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while adding the domain.", ex);
        }
    }

    public async Task<DomainReadDto> GetByIdAsync(int id)
    {
        var domain = await _repository.GetByIdAsync(id);
        if (domain == null) return null;

        return new DomainReadDto
        {
            Id = domain.Id,
            DomainName = domain.DomainName,
            Description = domain.Description,
            IsActive = domain.IsActive,
            ServerName = domain.Server?.ServerName ?? "N/A",
            ApplicationName = domain.Application?.AppName ?? "N/A",
            ServerId = domain.ServerId,
            ApplicationId = domain.Application?.Id ?? 0
        };
    }

    public async Task<IEnumerable<DomainReadDto>> GetAllAsync()
    {
        var domains = await _repository.GetAllAsync();
        return domains.Select(d => new DomainReadDto
        {
            Id = d.Id,
            DomainName = d.DomainName,
            Description = d.Description,
            IsActive = d.IsActive,
            ServerName = d.Server?.ServerName ?? "N/A",
            ApplicationName = d.Application?.AppName ?? "N/A",
            ServerId = d.ServerId,
            ApplicationId = d.Application?.Id ?? 0 // Add null check here
        });
    }

    // باقي الدوال زي ما هي
    public async Task<DomainReadDto> GetByNameAsync(string name)
    {
        var domain = await _repository.GetByNameAsync(name);
        if (domain == null) return null;

        return new DomainReadDto
        {
            Id = domain.Id,
            DomainName = domain.DomainName,
            Description = domain.Description,
            IsActive = domain.IsActive,
            ServerName = domain.Server?.ServerName ?? "N/A",
            ApplicationName = domain.Application?.AppName ?? "N/A",
            ServerId = domain.ServerId,
            ApplicationId = domain.Application?.Id ?? 0
        };
    }

    public async Task UpdateAsync(DomainUpdateDto dto)
    {
        var domainExists = await _repository.GetByNameAsync(dto.DomainName);
        var domain = await _repository.GetByIdAsync(dto.Id);
        if (domain == null) throw new Exception("Domain not found");
        if (string.IsNullOrWhiteSpace(dto.DomainName))
        {
            throw new ArgumentException("DomainName is required.");
        }
        domain.DomainName = dto.DomainName;
        domain.Description = dto.Description;
        domain.IsActive = dto.IsActive;
        domain.ServerId = dto.ServerId;
        domain.ApplicationId = dto.ApplicationId;
        if (dto.ApplicationId != 0)
        {
            var applicationExists = await _repository.ApplicationExistsAsync(dto.ApplicationId);
            if (!applicationExists)
            {
                throw new ArgumentException("Invalid ApplicationId. The application does not exist.");
            }
        }
        else
        {
            domain.ApplicationId = null;
        }
        if (domainExists != null && domainExists.Id != domain.Id)
        {
            throw new ArgumentException($"Domain with Name {dto.DomainName} already exists.");
        }
        await _repository.UpdateAsync(domain);
    }

    public async Task<Results> DeleteAsync(int id)
    {
        try
        {
            _logger.LogInformation("محاولة حذف النطاق ذو المعرف: {Id}", id);
            var result = await _repository.DeleteAsync(id);
            if (result.IsSuccess)
            {
                _logger.LogInformation("تم حذف النطاق ذو المعرف: {Id} بنجاح", id);
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "حدث خطأ أثناء حذف النطاق ذو المعرف {Id}: {Message}", id, ex.Message);
            return Results.Fail($"An error occurred while deleting the domain: {ex.Message}");
        }
    }

    public async Task<int> GetDomainsCountAsync()
    {
        return await _repository.GetDomainsCountAsync();
    }
    public async Task<int> GetDomainsCountsAsync()
    {
        return await _repository.GetDomainsCountsAsync();
    }

    public async Task<IEnumerable<DomainReadDto>> SearchAsync(DomainSearchCriteriaDto criteria)
    {
        var domains = await _repository.SearchAsync(criteria);
        //return _mapper.Map<IEnumerable<DomainReadDto>>(domains);
        return domains.Select(d => d.ToDto());
    }
}

public static class DomainMappingExtensions
{
    /// <summary>
    /// Maps TblDomain entity to DomainReadDto
    /// </summary>
    /// <param name="domain">The domain entity to map</param>
    /// <returns>DomainReadDto with mapped properties</returns>
    public static DomainReadDto ToDto(this TblDomain domain)
    {
        if (domain == null)
            throw new ArgumentNullException(nameof(domain));

        return new DomainReadDto
        {
            Id = domain.Id,
            DomainName = domain.DomainName,
            Description = domain.Description,
            IsActive = domain.IsActive,
            ServerId = domain.ServerId,
            ServerName = domain.Server?.ServerName ?? "N/A",
            ApplicationId = domain.ApplicationId ?? 0,
            ApplicationName = domain.Application?.AppName ?? "N/A"
        };
    }
}
