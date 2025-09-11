using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ApplicationRepo
{
    public class ApplicationRepository : IApplicationRepository
    {
        private readonly ApplicationDbContext _context;
        public ApplicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(TblApplication application)
        {
            await _context.tblApplications.AddAsync(application);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(TblApplication application)
        {
            _context.tblApplications.Update(application);
            await _context.SaveChangesAsync();
        }
        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب التطبيق مع العلاقات
                var application = await _context.tblApplications
                    .Include(a => a.ConfigurationSettings)
                    .Include(a => a.tblDomains)
                    .Include(a => a.tblAccount)
                    .FirstOrDefaultAsync(a => a.Id == id);

                // لو التطبيق مش موجود
                if (application == null)
                {
                    return Results.Fail("The application does not exist.");
                }

                // التحقق من السجلات المرتبطة وجمع أسماء الجداول
                var referencedTables = new List<string>();
                if (application.ConfigurationSettings.Any())
                {
                    referencedTables.Add("ConfigurationSettings");
                }
                if (application.tblDomains.Any())
                {
                    referencedTables.Add("tblDomains");
                }
                if (application.tblAccount != null)
                {
                    referencedTables.Add("tblAccount");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the application because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف التطبيق
                _context.tblApplications.Remove(application);
                await _context.SaveChangesAsync();
                return Results.Ok("The application was deleted successfully.");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the application: {ex.Message}");
            }
        }
        public async Task<TblApplication?> GetByIdAsync(int id) =>
            await _context.tblApplications
                .Include(a => a.AppTypeNavigation)
                .Include(a => a.Server)
                .FirstOrDefaultAsync(a => a.Id == id);
        public async Task<TblApplication?> GetByNameAsync(string name) =>
            await _context.tblApplications.FirstOrDefaultAsync(a => a.AppName == name);
        // الحصول على التطبيقات التي تعمل على سيرفرات من نوع داتابيز (ServerType = 1)

        public async Task<TblApplication?> GetByNameAndServerIdAsync(string appName, int? serverId)
        {
            return await _context.tblApplications
                .FirstOrDefaultAsync(a => a.AppName == appName && a.ServerId == serverId);
        }

        public async Task<IEnumerable<TblApplication>> GetAllAsync() =>
            await _context.tblApplications
                .Include(a => a.AppTypeNavigation)
                .Include(a => a.Server)
                    .ThenInclude(s => s.ServerTypeNavigation)
                .Include(a => a.Server)
                    .ThenInclude(s => s.ServerOSNavigation)
                // 1 هو معرف نوع داتابيز
                .ToListAsync();
        public async Task<int> GetApplicationsCountAsync() =>
            await _context.tblApplications.Where(a => a.IsActive == true).CountAsync();
        public async Task<int> GetApplicationsCountsAsync() =>
    await _context.tblApplications.CountAsync();
        // دالة البحث الجديدة
        public async Task<IEnumerable<TblApplication>> SearchAsync(ApplicationSearchCriteriaDto criteria)
        {
            if (criteria == null)
                return new List<TblApplication>();

            var query = _context.tblApplications
                .Include(a => a.AppTypeNavigation) // جلب بيانات AppType
                .Include(a => a.Server)           // جلب بيانات Server
                .AsQueryable();

            if (!string.IsNullOrEmpty(criteria.AppName))
                query = query.Where(a => a.AppName.Contains(criteria.AppName));
            if (!string.IsNullOrEmpty(criteria.AppUrl))
                query = query.Where(a => a.AppUrl.Contains(criteria.AppUrl));
            if (criteria.AppPort.HasValue)
                query = query.Where(a => a.AppPort == criteria.AppPort.Value.ToString());
            if (!string.IsNullOrEmpty(criteria.AppPool))
                query = query.Where(a => a.AppPool.Contains(criteria.AppPool));
            if (!string.IsNullOrEmpty(criteria.AppDesc))
                query = query.Where(a => a.AppDesc != null && a.AppDesc.Contains(criteria.AppDesc));
            if (criteria.AppType.HasValue)
                query = query.Where(a => a.AppType == criteria.AppType.Value);
            if (criteria.IsServiceOnline.HasValue)
                query = query.Where(a => a.IsServiceOnline == criteria.IsServiceOnline.Value);
            if (criteria.ServerId.HasValue)
                query = query.Where(a => a.ServerId == criteria.ServerId.Value);
            if (!string.IsNullOrEmpty(criteria.AppPhysicalPath))
                query = query.Where(a => a.AppPhysicalPath.Contains(criteria.AppPhysicalPath));
            if (criteria.IsActive.HasValue)
                query = query.Where(a => a.IsActive == criteria.IsActive.Value);

            return await query.ToListAsync();
        }
    }
}


