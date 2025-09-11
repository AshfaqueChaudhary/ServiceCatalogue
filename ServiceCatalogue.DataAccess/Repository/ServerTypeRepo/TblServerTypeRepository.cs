using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ServerTypeRepo
{
    public class TblServerTypeRepository : ITblServerTypeRepository
    {
        private readonly ApplicationDbContext _context;
        public TblServerTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TblServerType> CreateAsync(TblServerType entity)
        {
            await _context.tblServerTypes.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TblServerType> UpdateAsync(TblServerType entity)
        {
            _context.tblServerTypes.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب نوع السيرفر مع العلاقات
                var serverType = await _context.tblServerTypes
                    .Include(st => st.tblServers)
                    .FirstOrDefaultAsync(st => st.Id == id);

                // لو نوع السيرفر مش موجود
                if (serverType == null)
                {
                    return Results.Fail("The server type does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (serverType.tblServers.Any())
                {
                    referencedTables.Add("tblServers");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server type because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف نوع السيرفر
                _context.tblServerTypes.Remove(serverType);
                await _context.SaveChangesAsync();
                return Results.Ok("The server type was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the server type because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server type: {ex.Message}");
            }
        }

        public async Task<TblServerType?> GetByIdAsync(int id)
        {
            return await _context.tblServerTypes.FindAsync(id);
        }

        public async Task<IEnumerable<TblServerType>> GetAllAsync()
        {
            return await _context.tblServerTypes.ToListAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.tblServerTypes.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblServerTypes.CountAsync();
        }

        public async Task<IEnumerable<TblServerType>> GetByNameOrKeywordAsync(string keyword)
        {
            return await _context.tblServerTypes
                .Where(t => t.ServerTypeName.Contains(keyword))
                .ToListAsync();
        }
        public async Task<TblServerType> GetByNameAsync(string name)
        {
            return await _context.tblServerTypes
                .FirstOrDefaultAsync(a => a.ServerTypeName == name);
        }
    }
}
