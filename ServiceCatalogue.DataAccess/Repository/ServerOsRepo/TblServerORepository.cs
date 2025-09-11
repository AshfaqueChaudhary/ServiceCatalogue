using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.DataAccess.Repository.ServerOsRepo
{
    public class TblServerORepository : ITblServerORepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TblServerORepository> _logger;

        public TblServerORepository(ApplicationDbContext context, ILogger<TblServerORepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task AddAsync(TblServerO entity)
        {
            await _context.tblServerOs.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(TblServerO entity)
        {
            try
            {
                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب نظام تشغيل السيرفر مع العلاقات
                var serverOS = await _context.tblServerOs
                    .Include(os => os.tblServers)
                    .FirstOrDefaultAsync(os => os.Id == id);

                // لو نظام تشغيل السيرفر مش موجود
                if (serverOS == null)
                {
                    return Results.Fail("The server OS does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (serverOS.tblServers.Any())
                {
                    referencedTables.Add("tblServers");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server OS because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف نظام تشغيل السيرفر
                _context.tblServerOs.Remove(serverOS);
                await _context.SaveChangesAsync();
                return Results.Ok("The server OS was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the server OS because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server OS: {ex.Message}");
            }
        }

        public async Task<TblServerO?> GetByIdAsync(int id)
        {
            try
            {
                var result = await _context.tblServerOs.FindAsync(id);
                if (result == null)
                {
                    _logger.LogWarning("TblServerO with ID {Id} not found.", id);
                }
                return result;
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<IEnumerable<TblServerO>> GetAllAsync() =>
            await _context.tblServerOs.ToListAsync();

        public async Task<IEnumerable<TblServerO>> GetByNameOrKeywordAsync(string keyword) =>
            await _context.tblServerOs
                .Where(s => s.ServerOSName.Contains(keyword))
                .ToListAsync();

        public async Task<TblServerO?> GetByNameAsync(string name, int excludeId = 0)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return await _context.tblServerOs
                .FirstOrDefaultAsync(a => a.ServerOSName != null && a.ServerOSName.ToLower() == name.ToLower() && a.Id != excludeId);
        }
        public async Task<int> GetCountAsync() =>
            await _context.tblServerOs.Where(a => a.IsActive == true).CountAsync();
        public async Task<int> GetCountsAsync() =>
        await _context.tblServerOs.CountAsync();
    }

}
