using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.Repositories;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;


namespace ServiceCatalogue.DataAccess.Repository
{
    public class ConfigurationSettingsRepository : Repository<ConfigurationSettings>, IConfigurationSettingsRepository
    {
        public ConfigurationSettingsRepository(ApplicationDbContext context) : base(context) { }

        public async Task<ConfigurationSettings?> GetByIdWithDetailsAsync(int id)
        {
            // Includes are crucial for manual mapping in the service
            return await _dbSet
                .Include(c => c.Application)
                .Include(c => c.Account)
                .Include(c => c.EmailConfigurations) // Include the junction table records
                .ThenInclude(ec => ec.EmailSettings)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<ConfigurationSettings>> GetAllWithDetailsAsync()
        {
            // Includes are crucial for manual mapping in the service
            return await _dbSet
                .AsNoTracking() // Use NoTracking for read-only lists
                .Include(c => c.Application)
                .Include(c => c.Account)
                .Include(c => c.EmailConfigurations)
                .ThenInclude(ec => ec.EmailSettings)
                .ToListAsync();
        }

        public async Task<IEnumerable<ConfigurationSettings>> SearchAsync(ConfigurationSettingsSearchCriteriaDto criteria)
        {
            try
            {
                // Use _dbSet instead of _context.ConfigurationSettings for consistency
                var query = _dbSet
                    .Include(c => c.Account)
                    .Include(c => c.Application)
                    .Include(c => c.EmailConfigurations)
                        .ThenInclude(ec => ec.EmailSettings)
                    .AsQueryable();

                // Apply filters with null safety
                if (!string.IsNullOrEmpty(criteria?.ConfigurationSettingName))
                    query = query.Where(c => c.ConfigurationSettingName.Contains(criteria.ConfigurationSettingName));

                if (criteria?.AccountId.HasValue == true)
                    query = query.Where(c => c.AccountId == criteria.AccountId.Value);

                if (criteria?.ApplicationId.HasValue == true)
                    query = query.Where(c => c.ApplicationId == criteria.ApplicationId.Value);

                if (!string.IsNullOrEmpty(criteria?.SenderEmail))
                    query = query.Where(c => c.SenderEmail.Contains(criteria.SenderEmail));

                if (!string.IsNullOrEmpty(criteria?.SMTP_Server))
                    query = query.Where(c => c.SMTP_Server.Contains(criteria.SMTP_Server));

                if (criteria?.SMTP_Port.HasValue == true)
                    query = query.Where(c => c.SMTP_Port == criteria.SMTP_Port.Value);

                if (!string.IsNullOrEmpty(criteria?.ToEmailId))
                    query = query.Where(c => c.ToEmailId != null && c.ToEmailId.Contains(criteria.ToEmailId));

                if (!string.IsNullOrEmpty(criteria?.CCEmailId))
                    query = query.Where(c => c.CCEmailId != null && c.CCEmailId.Contains(criteria.CCEmailId));

                if (!string.IsNullOrEmpty(criteria?.TargetStartTime))
                    query = query.Where(c => c.TargetStartTime.ToString().Contains(criteria.TargetStartTime));

                if (criteria?.IsActive.HasValue == true)
                    query = query.Where(c => c.IsActive == criteria.IsActive.Value);

                if (!string.IsNullOrEmpty(criteria?.LinkedEmails))
                    query = query.Where(c => c.EmailConfigurations.Any(ec =>
                        ec.EmailSettings != null &&
                        ec.EmailSettings.EmailName != null &&
                        ec.EmailSettings.EmailName.Contains(criteria.LinkedEmails)));

                // Execute the query
                var result = await query.ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                throw new Exception($"Error searching configurations with criteria: {ex.Message}", ex);
            }
        }
    }
}