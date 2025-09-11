using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ServiceCatalogue.DataAccess.Repository.ITblServerEnvRepo
{
    public class TblServerEnvRepository : ITblServerEnvRepository
    {
        private readonly ApplicationDbContext _context;

        public TblServerEnvRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TblServerEnv> AddAsync(TblServerEnv entity)
        {
            _context.tblServerEnvs.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TblServerEnv?> GetByIdAsync(int id)
        {
            return await _context.tblServerEnvs.FindAsync(id);
        }

        public async Task<IEnumerable<TblServerEnv>> GetAllAsync()
        {
            return await _context.tblServerEnvs.ToListAsync();
        }


        public async Task<TblServerEnv?> GetByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return await _context.tblServerEnvs
                .FirstOrDefaultAsync(e => e.ServerEnvName != null && e.ServerEnvName.ToLower() == name.ToLower());
        }
        public async Task<TblServerEnv?> GetByNameAsync(string name, int excludeId = 0)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            return await _context.tblServerEnvs
                .FirstOrDefaultAsync(e => e.ServerEnvName != null && e.ServerEnvName.ToLower() == name.ToLower() && e.Id != excludeId);
        }
        public async Task<int> GetCountAsync()
        {
            return await _context.tblServerEnvs.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblServerEnvs.CountAsync();
        }


        public async Task<bool> UpdateAsync(TblServerEnv entity)
        {
            _context.tblServerEnvs.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب بيئة السيرفر مع العلاقات
                var serverEnv = await _context.tblServerEnvs
                    .Include(se => se.tblServers)
                    .FirstOrDefaultAsync(se => se.Id == id);

                // لو بيئة السيرفر مش موجودة
                if (serverEnv == null)
                {
                    return Results.Fail("The server environment does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (serverEnv.tblServers.Any())
                {
                    referencedTables.Add("tblServers");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server environment because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف بيئة السيرفر
                _context.tblServerEnvs.Remove(serverEnv);
                await _context.SaveChangesAsync();
                return Results.Ok("The server environment was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the server environment because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server environment: {ex.Message}");
            }
        }
        public async Task<IEnumerable<TblServerEnv>> GetByConditionAsync(Expression<Func<TblServerEnv, bool>> predicate)
        {
            return await _context.tblServerEnvs.Where(predicate).ToListAsync();
        }
    }
}