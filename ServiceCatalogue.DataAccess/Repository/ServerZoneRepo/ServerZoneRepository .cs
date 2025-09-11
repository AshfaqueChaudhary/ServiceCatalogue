using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ServerZoneRepo
{
    public class ServerZoneRepository : IServerZoneRepository
    {
        private readonly ApplicationDbContext _context;

        public ServerZoneRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TblServerZone>> GetAllAsync()
        {
            return await _context.tblServerZones.ToListAsync();
        }

        public async Task<TblServerZone?> GetByIdAsync(int id)
        {
            return await _context.tblServerZones.FindAsync(id);
        }

        public async Task<IEnumerable<TblServerZone>> GetByNameOrKeywordAsync(string keyword)
        {
            return await _context.tblServerZones
                .Where(s => s.ZoneName.Contains(keyword))
                .ToListAsync();
        }
        public async Task<TblServerZone> GetByNameAsync(string name)
        {
            return await _context.tblServerZones
                .FirstOrDefaultAsync(a => a.ZoneName == name);
        }
        public async Task<int> GetCountAsync()
        {
            return await _context.tblServerZones.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblServerZones.CountAsync();
        }

        public async Task<TblServerZone> CreateAsync(TblServerZone serverZone)
        {
            _context.tblServerZones.Add(serverZone);
            await _context.SaveChangesAsync();
            return serverZone;
        }

        public async Task<TblServerZone?> UpdateAsync(TblServerZone serverZone)
        {
            var existing = await _context.tblServerZones.FindAsync(serverZone.Id);
            if (existing == null) return null;

            existing.ZoneName = serverZone.ZoneName;
            existing.LastUpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب منطقة السيرفر مع العلاقات
                var serverZone = await _context.tblServerZones
                    .Include(sz => sz.tblServers)
                    .FirstOrDefaultAsync(sz => sz.Id == id);

                // لو منطقة السيرفر مش موجودة
                if (serverZone == null)
                {
                    return Results.Fail("The server zone does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (serverZone.tblServers.Any())
                {
                    referencedTables.Add("tblServers");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server zone because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف منطقة السيرفر
                _context.tblServerZones.Remove(serverZone);
                await _context.SaveChangesAsync();
                return Results.Ok("The server zone was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the server zone because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server zone: {ex.Message}");
            }
        }
    }

}
