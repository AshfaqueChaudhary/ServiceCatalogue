using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.DataAccess.Repository.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IConfigurationSettingsRepository? _configurationSettingsRepository;
        private IEmailSettingsRepository? _emailSettingsRepository;
        // Fields for other repositories...

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IConfigurationSettingsRepository ConfigurationSettings =>
            _configurationSettingsRepository ??= new ConfigurationSettingsRepository(_context);

        public IEmailSettingsRepository EmailSettings =>
            _emailSettingsRepository ??= new EmailSettingsRepository(_context);

        // Properties for other repositories...

        public Task<int> SaveChangesAsync()
        {
            // Central place to call SaveChanges on the DbContext
            return _context.SaveChangesAsync();
        }

        // Dispose pattern to release DbContext
        private bool disposed = false;
        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}