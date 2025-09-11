using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Repository.DomainRepo;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class DomainRepository : IDomainRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DomainRepository> _logger;
    public DomainRepository(ApplicationDbContext context, ILogger<DomainRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(TblDomain domain)
    {
        await _context.tblDomains.AddAsync(domain);
        await _context.SaveChangesAsync();
    }

    // باقي الدوال زي ما هي
    public async Task<IEnumerable<TblDomain>> GetAllAsync()
    {
        return await _context.tblDomains
            .Include(d => d.Server)
            .Include(d => d.Application)
            .ToListAsync();
    }

    public async Task<TblDomain> GetByIdAsync(int id)
    {
        return await _context.tblDomains
            .Include(d => d.Server)
            .Include(d => d.Application)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<TblDomain> GetByNameAsync(string name)
    {
        return await _context.tblDomains
            .Include(d => d.Server)
            .Include(d => d.Application)
            .FirstOrDefaultAsync(d => d.DomainName == name);
    }

    public async Task UpdateAsync(TblDomain domain)
    {
        _context.tblDomains.Update(domain);
        await _context.SaveChangesAsync();
    }

    public async Task<Results> DeleteAsync(int id)
    {
        try
        {
            // جلب النطاق
            var domain = await _context.tblDomains
                .Include(d => d.Application) // للتحقق من العلاقة مع التطبيق
                .Include(d => d.Server)      // للتحقق من العلاقة مع السيرفر
                .FirstOrDefaultAsync(d => d.Id == id);

            // لو النطاق مش موجود
            if (domain == null)
            {
                _logger.LogWarning("فشل الحذف: النطاق ذو المعرف {Id} غير موجود.", id);
                return Results.Fail("The domain does not exist.");
            }

            // التحقق من العلاقات (اختياري إذا كان فيه قيود في الـ Database)
            var referencedEntities = new List<string>();
            if (domain.Application != null)
            {
                referencedEntities.Add("TblApplication");
            }
            if (domain.Server != null)
            {
                referencedEntities.Add("TblServer");
            }

            // لو فيه علاقات (حسب إعدادات الـ Database)
            if (referencedEntities.Any())
            {
                string entitiesList = string.Join(" and ", referencedEntities);
                return Results.Fail($"Cannot delete the domain because it is referenced by {entitiesList}.");
            }

            // لو مفيش قيود، احذف النطاق
            _context.tblDomains.Remove(domain);
            await _context.SaveChangesAsync();
            return Results.Ok("The domain was deleted successfully.");
        }
        catch (DbUpdateException dbuex)
        {
            _logger.LogError(dbuex, "خطأ في قاعدة البيانات أثناء حذف النطاق ذو المعرف {Id}. قد يكون مرتبط ببيانات أخرى.", id);
            return Results.Fail($"Cannot delete the domain because it is referenced by other data: {dbuex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "حدث خطأ غير متوقع أثناء حذف النطاق ذو المعرف {Id}.", id);
            return Results.Fail($"An error occurred while deleting the domain: {ex.Message}");
        }
    }
    public async Task<int> GetDomainsCountAsync()
    {
        return await _context.tblDomains.Where(a => a.IsActive == true).CountAsync();
    }
    public async Task<int> GetDomainsCountsAsync()
    {
        return await _context.tblDomains.CountAsync();
    }


    public async Task<bool> ApplicationExistsAsync(int applicationId)
    {
        return await _context.tblApplications.AnyAsync(a => a.Id == applicationId);
    }

    //Search method based on criteria
    public async Task<IEnumerable<TblDomain>> SearchAsync(DomainSearchCriteriaDto criteria)
    {
        var query = _context.tblDomains
            .Include(d => d.Server)
            .Include(d => d.Application)
            .AsQueryable();

        if (!string.IsNullOrEmpty(criteria.DomainName))
        {
            query = query.Where(d => d.DomainName.Contains(criteria.DomainName));
        }

        if (!string.IsNullOrEmpty(criteria.Description))
        {
            query = query.Where(d => d.Description != null && d.Description.Contains(criteria.Description));
        }

        if (criteria.ServerId.HasValue)
        {
            query = query.Where(d => d.ServerId == criteria.ServerId.Value);
        }

        if (criteria.ApplicationId.HasValue)
        {
            query = query.Where(d => d.ApplicationId == criteria.ApplicationId.Value);
        }

        if (criteria.IsActive.HasValue)
        {
            query = query.Where(d => d.IsActive == criteria.IsActive.Value);
        }

        return await query.ToListAsync();
    }
}