using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.DataBaseRepo
{
    public class TblDatabaseRepository : ITblDatabaseRepository
    {
        private readonly ApplicationDbContext _context;

        public TblDatabaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TblDatabase> CreateAsync(TblDatabase database)
        {
            _context.tblDatabases.Add(database);
            await _context.SaveChangesAsync();
            return database;
        }
        public async Task<TblDatabase> UpdateAsync(TblDatabase database)
        {
            _context.tblDatabases.Update(database);
            await _context.SaveChangesAsync();
            return database;
        }
        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب قاعدة البيانات مع العلاقة
                var database = await _context.tblDatabases
                    .Include(db => db.Server)
                    .FirstOrDefaultAsync(db => db.Id == id);

                // لو قاعدة البيانات مش موجودة
                if (database == null)
                {
                    return Results.Fail("The database does not exist.");
                }

                // التحقق من العلاقات (اختياري إذا كان فيه قيود في الـ Database)
                var referencedEntities = new List<string>();
                if (database.Server != null)
                {
                    referencedEntities.Add("TblServer");
                }

                // لو فيه علاقات (حسب إعدادات الـ Database)
                if (referencedEntities.Any())
                {
                    string entitiesList = string.Join(" and ", referencedEntities);
                    return Results.Fail($"Cannot delete the database because it is referenced by {entitiesList}.");
                }

                // لو مفيش قيود، احذف قاعدة البيانات
                _context.tblDatabases.Remove(database);
                await _context.SaveChangesAsync();
                return Results.Ok("The database was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                return Results.Fail($"Cannot delete the database because it is referenced by other data: {dbuex.Message}");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the database: {ex.Message}");
            }
        }
        public async Task<TblDatabase?> GetByIdAsync(int id)
        {
            return await _context.tblDatabases
                .Include(d => d.Server)        // جلب بيانات السيرفر
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<IEnumerable<TblDatabase>> GetAllAsync()
        {
            return await _context.tblDatabases
                .Include(a => a.Server) // نجيب بيانات الـ Server
                /*.Where(a => a.Server.ServerType == 2)*/ // فلترة الـ Servers اللي ServerType بتاعها 1 (Database)
                .ToListAsync();
        }
        public async Task<int> GetCountAsync()
        {
            return await _context.tblDatabases.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _context.tblDatabases.CountAsync();
        }
        public async Task<IEnumerable<TblDatabase>> GetByNameOrKeywordAsync(string keyword)
        {
            return await _context.tblDatabases
                .Where(db => db.DbName.Contains(keyword))
                .ToListAsync();
        }
        // دالة البحث الجديدة
        public async Task<IEnumerable<TblDatabase>> SearchAsync(TblDatabaseSearchCriteriaDto criteria)
        {
            if (criteria == null)
                return new List<TblDatabase>();

            var query = _context.tblDatabases
                .Include(d => d.Server)        // جلب بيانات السيرفر
                .AsQueryable();

            if (!string.IsNullOrEmpty(criteria.DbName))
                query = query.Where(d => d.DbName.Contains(criteria.DbName));
            if (!string.IsNullOrEmpty(criteria.DbDesc))
                query = query.Where(d => d.DbDesc != null && d.DbDesc.Contains(criteria.DbDesc));
            if (criteria.DbTypeId.HasValue)
                query = query.Where(d => d.DbTypeId == criteria.DbTypeId.Value);
            if (criteria.ServerId.HasValue)
                query = query.Where(d => d.ServerId == criteria.ServerId.Value);
            if (criteria.IsActive.HasValue)
                query = query.Where(d => d.IsActive == criteria.IsActive.Value);
            if (criteria.DbNeedToMoveToRac.HasValue)
                query = query.Where(d => d.DbNeedToMoveToRAC == criteria.DbNeedToMoveToRac.Value);
            if (criteria.DbMovedToRac.HasValue)
                query = query.Where(d => d.DbMovedToRAC == criteria.DbMovedToRac.Value);

            return await query.ToListAsync();
        }
        public async Task<TblDatabase?> GetByNameAsync(string name)
        {
            return await _context.tblDatabases
                .FirstOrDefaultAsync(db => db.DbName == name);
        }
        public async Task<IEnumerable<TblServer>> GetDatabaseServersAsync()
        {
            // نفترض أن ServerType = X يمثل نوع سيرفر "داتابيز"
            // يمكنك استبدال X بالقيمة الفعلية لنوع الداتابيز من جدول ServerType
            int databaseServerTypeId = await _context.tblServerTypes
                .Where(t => t.ServerTypeName.Contains("Database") || t.ServerTypeName.Contains("DataBase"))
                .Select(t => t.Id)
                .FirstOrDefaultAsync();

            if (databaseServerTypeId == 0)
            {
                // إذا لم نجد نوع الداتابيز في الجدول، نرجع قائمة فارغة
                return new List<TblServer>();
            }

            return await _context.tblServers
                .Include(s => s.ServerOSNavigation)
                .Include(s => s.OSVersionNavigation)
                .Include(s => s.ServerEnvNavigation)
                .Include(s => s.ServerTypeNavigation)
                .Include(s => s.OwnerNavigation)
                .Include(s => s.ZoneNavigation)
                .Where(s => s.ServerType == databaseServerTypeId)
                .ToListAsync();
        }
    }
}