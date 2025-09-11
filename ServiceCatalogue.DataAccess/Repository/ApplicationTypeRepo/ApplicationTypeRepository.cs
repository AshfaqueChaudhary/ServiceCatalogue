using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ApplicationTypeRepo
{
    public class ApplicationTypeRepository : IApplicationTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public ApplicationTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TblApplicationType entity)
        {
            await _context.tblApplicationTypes.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TblApplicationType entity)
        {
            _context.tblApplicationTypes.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب نوع التطبيق مع العلاقات
                var applicationType = await _context.tblApplicationTypes
                    .Include(at => at.tblApplications)
                    .FirstOrDefaultAsync(at => at.Id == id);

                // لو نوع التطبيق مش موجود
                if (applicationType == null)
                {
                    return Results.Fail("The application type does not exist.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (applicationType.tblApplications.Any())
                {
                    referencedTables.Add("tblApplications");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the application type because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف نوع التطبيق
                _context.tblApplicationTypes.Remove(applicationType);
                await _context.SaveChangesAsync();
                return Results.Ok("The application type was deleted successfully.");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the application type: {ex.Message}");
            }
        }

        public async Task<TblApplicationType?> GetByIdAsync(int id)
        {
            return await _context.tblApplicationTypes.FindAsync(id);
        }

        public async Task<IEnumerable<TblApplicationType>> GetAllAsync()
        {
            return await _context.tblApplicationTypes.ToListAsync();
        }

        public async Task<IEnumerable<TblApplicationType>> GetByNameOrKeywordAsync(string keyword)
        {
            return await _context.tblApplicationTypes
                .Where(t => t.Name.Contains(keyword))
                .ToListAsync();
        }


        public async Task<TblApplicationType?> GetByNameAsync(string name) =>
        await _context.tblApplicationTypes.FirstOrDefaultAsync(a => a.Name == name);


        public async Task<int> GetCountAsync()
        {
            return await _context.tblApplicationTypes.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblApplicationTypes.CountAsync();
        }
    }
}
