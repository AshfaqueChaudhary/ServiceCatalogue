using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ServiceCatalogue.DataAccess.Repository.Repositories
{

    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public virtual async Task<bool> ExistsAsync(int id)
        {
            // FindAsync is efficient for PK lookup
            var entity = await _dbSet.FindAsync(id);
            return entity != null;
        }

        public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public virtual async Task<int> CountAsync()
        {
            return await _dbSet.CountAsync();
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.CountAsync(predicate);
        }

        // Write operations - NO SaveChangesAsync() here!
        public virtual void Add(T entity)
        {
            try
            {
                _dbSet.Add(entity);
            }
            catch (Exception)
            {

                throw;
            }

        }


        public virtual void Update(T entity)
        {
            // Ensure the entity is tracked and marked as modified.
            _dbSet.Attach(entity); // Attach if not tracked
            _context.Entry(entity).State = EntityState.Modified;
            // Alternatively, _dbSet.Update(entity) marks the entire entity as modified.
        }

        public virtual void Delete(T entity)
        {
            // Ensure the entity is tracked before removing.
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                _dbSet.Attach(entity);
            }
            _dbSet.Remove(entity);
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // جلب إعدادات التكوين مع العلاقات
                var configurationSettings = await _context.ConfigurationSettings
                    .Include(cs => cs.EmailConfigurations)
                    .FirstOrDefaultAsync(cs => cs.Id == id);

                // لو إعدادات التكوين مش موجودة
                if (configurationSettings == null)
                {
                    // Fix: Throwing an exception with a proper message
                    throw new Exception($"فشل الحذف: إعدادات التكوين ذات المعرف {id} غير موجودة.");
                }

                // التحقق من السجلات المرتبطة
                var referencedTables = new List<string>();
                if (configurationSettings.EmailConfigurations.Any())
                {
                    referencedTables.Add("EmailConfigurations");
                }

                // لو فيه جداول مرتبطة، ارجع رسالة خطأ
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the configuration settings because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // لو مفيش سجلات مرتبطة، احذف إعدادات التكوين
                _context.ConfigurationSettings.Remove(configurationSettings);
                await _context.SaveChangesAsync();
                return Results.Ok("The configuration settings was deleted successfully.");
            }
            catch (DbUpdateException dbuex)
            {
                // Fix: Correctly create a new exception with a single message parameter
                throw new Exception($"خطأ في قاعدة البيانات أثناء حذف إعدادات التكوين ذات المعرف {id}. قد تكون مرتبطة ببيانات أخرى.", dbuex);
            }
            catch (Exception ex)
            {
                // Fix: Correctly use the Exception constructor with a single message parameter
                throw new Exception($"حدث خطأ غير متوقع أثناء حذف إعدادات التكوين ذات المعرف {id}.", ex);
            }
        }
        public virtual void AddRange(IEnumerable<T> entities)
        {
            _dbSet.AddRange(entities);
        }

        public virtual void DeleteRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }
    }
}
