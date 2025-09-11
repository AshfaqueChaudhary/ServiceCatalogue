using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ServerOwnerRepo
{
    /// <summary>
    /// تنفيذ Repository باستخدام Entity Framework Core.
    /// يتم فيه التعامل فقط مع عمليات الوصول للبيانات.
    /// </summary>
    public class ServerOwnerRepository : IServerOwnerRepository
    {
        private readonly ApplicationDbContext _context;

        // يتم حقن الـ DbContext من خلال الـ Dependency Injection
        public ServerOwnerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TblServerOwner entity)
        {
            await _context.tblServerOwners.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TblServerOwner entity)
        {
            _context.tblServerOwners.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب مالك السيرفر مع العلاقات
                var serverOwner = await _context.tblServerOwners
                    .Include(so => so.tblServers)
                    .FirstOrDefaultAsync(so => so.Id == id);

                // لو مالك السيرفر مش موجود
                if (serverOwner == null)
                {
                    return Results.Fail("The server owner does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (serverOwner.tblServers.Any())
                {
                    referencedTables.Add("tblServers");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server owner because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف مالك السيرفر
                _context.tblServerOwners.Remove(serverOwner);
                await _context.SaveChangesAsync();
                return Results.Ok("The server owner was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the server owner because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server owner: {ex.Message}");
            }
        }

        public async Task<TblServerOwner?> GetByIdAsync(int id)
        {
            return await _context.tblServerOwners.FindAsync(id);
        }

        public async Task<IEnumerable<TblServerOwner>> GetAllAsync()
        {
            return await _context.tblServerOwners.ToListAsync();
        }

        public async Task<IEnumerable<TblServerOwner>> GetByNameOrKeywordAsync(string keyword)
        {
            return await _context.tblServerOwners
                .Where(e => e.ServerOwnerName.Contains(keyword))
                .ToListAsync();
        }
        public async Task<TblServerOwner?> GetByNameAsync(string name) =>
await _context.tblServerOwners.FirstOrDefaultAsync(a => a.ServerOwnerName == name);

        public async Task<int> GetCountAsync()
        {
            return await _context.tblServerOwners.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblServerOwners.CountAsync();
        }
    }
}
