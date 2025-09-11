using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.Repositories;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository
{
    public class EmailSettingsRepository : Repository<EmailSettings>, IEmailSettingsRepository
    {
        public EmailSettingsRepository(ApplicationDbContext context) : base(context) { }

        public async Task<bool> AreAllExistAsync(IEnumerable<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                return true; // An empty list of IDs is considered "all exist"
            }
            var distinctIds = ids.Distinct().ToList(); // Avoid duplicate checks
            var existingCount = await _dbSet.CountAsync(e => distinctIds.Contains(e.Id));
            return existingCount == distinctIds.Count;
        }

        public async Task<EmailSettings?> GetByEmailNameAsync(string emailName)
        {
            if (string.IsNullOrWhiteSpace(emailName)) return null;
            // Consider database collation for case sensitivity if needed
            return await _dbSet
                .FirstOrDefaultAsync(e => e.EmailName != null && e.EmailName.ToLower() == emailName.ToLower());
        }

        public async Task<EmailSettings?> GetByIdWithConfigurationsAsync(int id)
        {
            return await _dbSet
                .Include(e => e.EmailConfigurations)
                    .ThenInclude(ec => ec.ConfigurationSettings)
                        .ThenInclude(cs => cs.Account)
                .Include(e => e.EmailConfigurations)
                    .ThenInclude(ec => ec.ConfigurationSettings)
                        .ThenInclude(cs => cs.Application)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<EmailSettings>> GetAllWithConfigurationsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(e => e.EmailConfigurations)
                    .ThenInclude(ec => ec.ConfigurationSettings)
                        .ThenInclude(cs => cs.Account)
                .Include(e => e.EmailConfigurations)
                    .ThenInclude(ec => ec.ConfigurationSettings)
                        .ThenInclude(cs => cs.Application)
                .ToListAsync();
        }

        public async Task<EmailSettings?> GetByIdWithAllDetailsAsync(int id)
        {
            // تأكد من أن نموذج EmailConfiguration يحتوي على Navigation Property لـ ConfigurationSettings
            // (مثل public ConfigurationSettings ConfigurationSettings { get; set; })
            return await _dbSet
               .Include(e => e.EmailConfigurations)         // جلب جدول الربط
                   .ThenInclude(ec => ec.ConfigurationSettings) // جلب ConfigurationSettings المرتبطة
               .FirstOrDefaultAsync(e => e.Id == id);
        }

        //search linked email
        public async Task<IEnumerable<EmailSettings>> SearchAsync(EmailSettingsSearchCriteriaDto criteria)
        {
            //var query = _context.EmailSettings
            //    .Include(e => e.EmailConfigurations)
            //        .ThenInclude(ec => ec.ConfigurationSettings)
            //    .AsQueryable();

            var query = _context.EmailSettings
                .Include(e => e.EmailConfigurations)
                    .ThenInclude(ec => ec.ConfigurationSettings)
                        .ThenInclude(cs => cs.Account)  // Add this
                .Include(e => e.EmailConfigurations)
                    .ThenInclude(ec => ec.ConfigurationSettings)
                        .ThenInclude(cs => cs.Application)  // Add this
                .AsQueryable();

            if (!string.IsNullOrEmpty(criteria.EmailName))
            {
                query = query.Where(e => e.EmailName != null && e.EmailName.Contains(criteria.EmailName));
            }

            if (!string.IsNullOrEmpty(criteria.Emp_No))
            {
                // Try to parse the string to int for exact match
                if (int.TryParse(criteria.Emp_No, out int empNoValue))
                {
                    query = query.Where(e => e.Emp_No == empNoValue);
                }
                // Alternative: search by string representation of the number
                // query = query.Where(e => e.Emp_No.ToString().Contains(criteria.Emp_No));
            }

            if (!string.IsNullOrEmpty(criteria.Emp_Name))
            {
                query = query.Where(e => e.Emp_Name != null && e.Emp_Name.Contains(criteria.Emp_Name));
            }

            if (criteria.Status.HasValue)
            {
                query = query.Where(e => e.Status == criteria.Status.Value);
            }

            if (!string.IsNullOrEmpty(criteria.LinkedConfigurations))
            {
                query = query.Where(e => e.EmailConfigurations.Any(ec =>
                    ec.ConfigurationSettings != null &&
                    ec.ConfigurationSettings.ConfigurationSettingName != null &&
                    ec.ConfigurationSettings.ConfigurationSettingName.Contains(criteria.LinkedConfigurations)));
            }

            return await query.ToListAsync();
        }
    }
}