using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ServerOsVerRepo
{
    /// <summary>
    /// تنفيذ Repository باستخدام Entity Framework Core.
    /// يلتزم بمبدأ المسؤولية الواحدة بحيث تتعامل هذه الكلاس مع الوصول للبيانات فقط.
    /// </summary>
    public class ServerOsVersionRepository : IServerOsVersionRepository
    {
        private readonly ApplicationDbContext _context;

        // حقن DbContext عبر الـ Dependency Injection
        public ServerOsVersionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TblServerOSVersion entity)
        {
            try
            {
                await _context.tblServerOSVersions.AddAsync(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task UpdateAsync(TblServerOSVersion entity)
        {
            _context.tblServerOSVersions.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب إصدار نظام التشغيل مع العلاقات
                var serverOSVersion = await _context.tblServerOSVersions
                    .Include(os => os.tblServers)
                    .FirstOrDefaultAsync(os => os.Id == id);

                // لو إصدار نظام التشغيل مش موجود
                if (serverOSVersion == null)
                {
                    return Results.Fail("The server OS version does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (serverOSVersion.tblServers.Any())
                {
                    referencedTables.Add("tblServers");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server OS version because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف إصدار نظام التشغيل
                _context.tblServerOSVersions.Remove(serverOSVersion);
                await _context.SaveChangesAsync();
                return Results.Ok("The server OS version was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the server OS version because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server OS version: {ex.Message}");
            }
        }

        public async Task<TblServerOSVersion?> GetByIdAsync(int id)
        {
            return await _context.tblServerOSVersions.FindAsync(id);
        }

        public async Task<IEnumerable<TblServerOSVersion>> GetAllAsync()
        {
            return await _context.tblServerOSVersions.ToListAsync();
        }

        public async Task<IEnumerable<TblServerOSVersion>> GetByNameOrKeywordAsync(string keyword)
        {
            return await _context.tblServerOSVersions
                .Where(e => e.ServerOSVerName.Contains(keyword))
                .ToListAsync();
        }
        public async Task<bool> IsNameExistsAsync(string name)
        {
            return await _context.tblServerOSVersions
                .AnyAsync(e => e.ServerOSVerName == name);
        }

        public async Task<TblServerOSVersion?> GetByNameAsync(string name) =>
await _context.tblServerOSVersions.FirstOrDefaultAsync(a => a.ServerOSVerName == name);
        public async Task<int> GetCountAsync()
        {
            return await _context.tblServerOSVersions.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblServerOSVersions.CountAsync();
        }
    }
}
