using ServiceCatalogue.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.DataAccess.Repository.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IConfigurationSettingsRepository ConfigurationSettings { get; }
        IEmailSettingsRepository EmailSettings { get; }
        // Add other repositories as needed...

        Task<int> SaveChangesAsync();
    }
}
