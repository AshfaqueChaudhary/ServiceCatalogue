using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.DashBoardDtos;
using ServiceCatalogue.Business.Services.AccountServices;
using ServiceCatalogue.Business.Services.ApplicationServices;
using ServiceCatalogue.Business.Services.ApplicationTypeServices;
using ServiceCatalogue.Business.Services.DashBoardServices;
using ServiceCatalogue.Business.Services.DataBaseServices;
using ServiceCatalogue.Business.Services.DBObjectServices;
using ServiceCatalogue.Business.Services.DomainServices;
using ServiceCatalogue.Business.Services.ServerEnvServices;
using ServiceCatalogue.Business.Services.ServerOsVerServices;
using ServiceCatalogue.Business.Services.ServerOwnerServices;
using ServiceCatalogue.Business.Services.ServersServices;
using ServiceCatalogue.Business.Services.ServerTypeServices;
using ServiceCatalogue.Business.Services.ServerZoneServices;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.Business.Services.DashboardServices
{
    public class DashboardService : IDashboardService
    {
        private readonly IVServerService _serverService;
        private readonly IAccountService _accountService;
        private readonly IApplicationService _applicationService;
        private readonly IDomainService _domainService;
        private readonly IServerOwnerService _serverOwnerService;
        private readonly IApplicationTypeService _applicationTypeService;
        private readonly IServerOsVersionService _serverOsVersionService;
        private readonly IServerZoneService _serverZoneService;
        private readonly ITblDatabaseService _dataBaseService;
        private readonly ITblServerEnvService _serverEnvService;
        private readonly ITblServerTypeService _serverType;
        private readonly IConfigurationSettingsService _configService;
        private readonly IEmailSettingsService _emailService;
        private readonly IDBObjectService _dbObjectService;
        private readonly ApplicationDbContext _context; // للبحث المباشر

        public DashboardService(
            IVServerService serverService,
            IAccountService accountService,
            IApplicationService applicationService,
            IDomainService domainService,
            IServerOwnerService serverOwnerService,
            IApplicationTypeService applicationTypeService,
            IServerOsVersionService serverOsVersionService,
            IServerZoneService serverZoneService,
            ITblDatabaseService databaseService,
            ITblServerEnvService serverEnvService,
            ITblServerTypeService serverType,
            IConfigurationSettingsService configService,
            IEmailSettingsService emailSettingsService,
            IDBObjectService dbObjectService,
            ApplicationDbContext context)
        {
            _serverService = serverService;
            _accountService = accountService;
            _applicationService = applicationService;
            _domainService = domainService;
            _serverOwnerService = serverOwnerService;
            _applicationTypeService = applicationTypeService;
            _serverOsVersionService = serverOsVersionService;
            _serverZoneService = serverZoneService;
            _dataBaseService = databaseService;
            _serverEnvService = serverEnvService;
            _serverType = serverType;
            _context = context;
            _emailService = emailSettingsService;
            _configService = configService;
            _dbObjectService = dbObjectService;
        }

        public async Task<DashboardDto> GetDashboardDataAsync()
        {
            var dashboard = new DashboardDto
            {
                ServerCount = await _serverService.GetCountAsync(),
                AccountCount = await _accountService.GetCountAsync(),
                ApplicationCount = await _applicationService.GetApplicationsCountAsync(),
                DomainCount = await _domainService.GetDomainsCountAsync(),
                ServerOwnerCount = await _serverOwnerService.GetCountAsync(),
                ApplicationTypeCount = await _applicationTypeService.GetCountAsync(),
                ServerOsVersionCount = await _serverOsVersionService.GetCountAsync(),
                ServerZoneCount = await _serverZoneService.GetCountAsync(),
                DatabaseCount = await _dataBaseService.GetCountAsync(),
                ServerEnvCount = await _serverEnvService.GetCountAsync(),
                ServerTypeCount = await _serverType.GetCountAsync(),
                ConfigurationSettings = await _configService.GetConfigurationCountAsync(),
                EmailSettingCount = await _emailService.GetEmailsCountAsync(),
                DBObjectCount = await _dbObjectService.GetCountAsync() // Uncomment if you have a method for this

            };

            return dashboard;
        }
        public async Task<List<DashboardViewModel>> SearchDashboardAsync(DashboardSearchCriteriaDto criteria)
        {
            var query = from server in _context.tblServers
                        join account in _context.tblAccounts on server.Id equals account.ServerId into accounts
                        from account in accounts.DefaultIfEmpty()
                        join app in _context.tblApplications on account.ApplicationId equals app.Id into apps
                        from app in apps.DefaultIfEmpty()
                        join domain in _context.tblDomains on server.Id equals domain.ServerId into domains
                        from domain in domains.DefaultIfEmpty()
                        join owner in _context.tblServerOwners on server.Id equals owner.Id into owners
                        from owner in owners.DefaultIfEmpty()
                        join os in _context.tblServerOs on server.Id equals os.Id into oses
                        from os in oses.DefaultIfEmpty()
                        join osVer in _context.tblServerOSVersions on server.Id equals osVer.Id into osVers
                        from osVer in osVers.DefaultIfEmpty()
                        join zone in _context.tblServerZones on server.Id equals zone.Id into zones
                        from zone in zones.DefaultIfEmpty()
                        join db in _context.tblDatabases on server.Id equals db.ServerId into dbs
                        from db in dbs.DefaultIfEmpty()
                        join env in _context.tblServerEnvs on server.Id equals env.Id into envs
                        from env in envs.DefaultIfEmpty()
                        join type in _context.tblServerTypes on server.Id equals type.Id into types
                        from type in types.DefaultIfEmpty()
                        join appType in _context.tblApplicationTypes on app.AppType equals appType.Id into appTypes
                        from appType in appTypes.DefaultIfEmpty()
                        where server.IsActive // يمكنك إزالة هذا لو عايز كل البيانات بغض النظر عن IsActive
                        select new DashboardViewModel
                        {
                            Id = server.Id,
                            ServerName = server.ServerName,
                            ServerIP = server.ServerIP,
                            AccountName = account != null ? account.Name : null,
                            AccountPassword = account != null ? account.Password : null,
                            ApplicationName = app != null ? app.AppName : null,
                            ApplicationTypeId = app != null ? app.AppType : null,
                            ApplicationTypeName = appType != null ? appType.Name : null,
                            DomainName = domain != null ? domain.DomainName : null,
                            ServerOwnerName = owner != null ? owner.ServerOwnerName : null,
                            ServerOsName = os != null ? os.ServerOSName : null,
                            ServerOsVerName = osVer != null ? osVer.ServerOSVerName : null,
                            ServerZoneName = zone != null ? zone.ZoneName : null,
                            DatabaseName = db != null ? db.DbName : null,
                            ServerEnvName = env != null ? env.ServerEnvName : null,
                            ServerTypeName = type != null ? type.ServerTypeName : null,
                            Description = server.Description ?? account.Description ?? domain.Description,
                            IsActive = server.IsActive
                        };

            // تطبيق معايير البحث
            if (criteria.ServerNames.Any())
                query = query.Where(x => criteria.ServerNames.Any(sn => x.ServerName.Contains(sn)));
            if (criteria.ServerIPs.Any())
                query = query.Where(x => criteria.ServerIPs.Any(ip => x.ServerIP.Contains(ip)));
            if (criteria.AccountNames.Any())
                query = query.Where(x => x.AccountName != null && criteria.AccountNames.Any(an => x.AccountName.Contains(an)));
            if (criteria.ApplicationNames.Any())
                query = query.Where(x => x.ApplicationName != null && criteria.ApplicationNames.Any(an => x.ApplicationName.Contains(an)));
            if (criteria.ApplicationTypeIds.Any())
                query = query.Where(x => x.ApplicationTypeId.HasValue && criteria.ApplicationTypeIds.Contains(x.ApplicationTypeId.Value));
            if (criteria.ApplicationTypeNames.Any())
                query = query.Where(x => x.ApplicationTypeName != null && criteria.ApplicationTypeNames.Any(atn => x.ApplicationTypeName.Contains(atn)));
            if (criteria.DomainNames.Any())
                query = query.Where(x => x.DomainName != null && criteria.DomainNames.Any(dn => x.DomainName.Contains(dn)));
            if (criteria.ServerOwnerNames.Any())
                query = query.Where(x => x.ServerOwnerName != null && criteria.ServerOwnerNames.Any(son => x.ServerOwnerName.Contains(son)));
            if (criteria.ServerOsVersions.Any())
                query = query.Where(x => x.ServerOsVerName != null && criteria.ServerOsVersions.Any(sov => x.ServerOsVerName.Contains(sov)));
            if (criteria.ServerZoneNames.Any())
                query = query.Where(x => x.ServerZoneName != null && criteria.ServerZoneNames.Any(szn => x.ServerZoneName.Contains(szn)));
            if (criteria.DatabaseNames.Any())
                query = query.Where(x => x.DatabaseName != null && criteria.DatabaseNames.Any(dbn => x.DatabaseName.Contains(dbn)));
            if (criteria.ServerEnvNames.Any())
                query = query.Where(x => x.ServerEnvName != null && criteria.ServerEnvNames.Any(sen => x.ServerEnvName.Contains(sen)));
            if (criteria.ServerTypeNames.Any())
                query = query.Where(x => x.ServerTypeName != null && criteria.ServerTypeNames.Any(stn => x.ServerTypeName.Contains(stn)));
            if (!string.IsNullOrWhiteSpace(criteria.Description))
                query = query.Where(x => x.Description != null && x.Description.Contains(criteria.Description));

            return await query.ToListAsync();
        }

        // دوال الفلترة لكل كيان
        private IQueryable<TblServer> ApplyServerFilters(IQueryable<TblServer> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(s => criteria.ServerNames.Any(sn => s.ServerName.Contains(sn)));
            if (criteria.ServerIPs?.Any() == true)
                query = query.Where(s => criteria.ServerIPs.Any(ip => s.ServerIP.Contains(ip)));
            if (!string.IsNullOrWhiteSpace(criteria.Description))
                query = query.Where(s => s.Description != null && s.Description.Contains(criteria.Description));
            return query;
        }

        private IQueryable<TtblAccount> ApplyAccountFilters(IQueryable<TtblAccount> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(a => criteria.ServerNames.Any(sn => a.Server.ServerName.Contains(sn)));
            if (criteria.ApplicationNames?.Any() == true)
                query = query.Where(a => a.Application != null && criteria.ApplicationNames.Any(an => a.Application.AppName.Contains(an)));
            if (criteria.AccountNames?.Any() == true)
                query = query.Where(a => criteria.AccountNames.Any(an => a.Name.Contains(an)));
            if (!string.IsNullOrWhiteSpace(criteria.Description))
                query = query.Where(a => a.Description != null && a.Description.Contains(criteria.Description));
            return query;
        }

        private IQueryable<TblApplication> ApplyApplicationFilters(IQueryable<TblApplication> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(a => a.Server != null && criteria.ServerNames.Any(sn => a.Server.ServerName.Contains(sn)));
            if (criteria.ApplicationNames?.Any() == true)
                query = query.Where(a => criteria.ApplicationNames.Any(an => a.AppName.Contains(an)));
            if (criteria.ApplicationTypeIds?.Any() == true)
                query = query.Where(a => criteria.ApplicationTypeIds.Contains(a.AppType));
            return query;
        }

        private IQueryable<TblDomain> ApplyDomainFilters(IQueryable<TblDomain> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(d => d.Server != null && criteria.ServerNames.Any(sn => d.Server.ServerName.Contains(sn)));
            if (criteria.DomainNames?.Any() == true)
                query = query.Where(d => criteria.DomainNames.Any(dn => d.DomainName.Contains(dn)));
            if (criteria.ApplicationNames?.Any() == true)
                query = query.Where(d => d.Application != null && criteria.ApplicationNames.Any(an => d.Application.AppName.Contains(an)));
            if (!string.IsNullOrWhiteSpace(criteria.Description))
                query = query.Where(d => d.Description != null && d.Description.Contains(criteria.Description));
            return query;
        }

        private IQueryable<TblServerOwner> ApplyServerOwnerFilters(IQueryable<TblServerOwner> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerOwnerNames?.Any() == true)
                query = query.Where(so => criteria.ServerOwnerNames.Any(son => so.ServerOwnerName.Contains(son)));
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(so => so.tblServers.Any(s => criteria.ServerNames.Any(sn => s.ServerName.Contains(sn))));
            return query;
        }

        private IQueryable<TblApplicationType> ApplyApplicationTypeFilters(IQueryable<TblApplicationType> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ApplicationTypeNames?.Any() == true)
                query = query.Where(at => criteria.ApplicationTypeNames.Any(atn => at.Name.Contains(atn)));
            if (criteria.ApplicationNames?.Any() == true)
                query = query.Where(at => at.tblApplications.Any(a => criteria.ApplicationNames.Any(an => a.AppName.Contains(an))));
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(at => at.tblApplications.Any(a => a.Server != null && criteria.ServerNames.Any(sn => a.Server.ServerName.Contains(sn))));
            return query;
        }

        private IQueryable<TblServerOSVersion> ApplyServerOsVersionFilters(IQueryable<TblServerOSVersion> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerOsVersions?.Any() == true)
                query = query.Where(sov => criteria.ServerOsVersions.Any(sovn => sov.ServerOSVerName.Contains(sovn)));
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(sov => sov.tblServers.Any(s => criteria.ServerNames.Any(sn => s.ServerName.Contains(sn))));
            return query;
        }

        private IQueryable<TblServerZone> ApplyServerZoneFilters(IQueryable<TblServerZone> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerZoneNames?.Any() == true)
                query = query.Where(sz => criteria.ServerZoneNames.Any(szn => sz.ZoneName.Contains(szn)));
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(sz => sz.tblServers.Any(s => criteria.ServerNames.Any(sn => s.ServerName.Contains(sn))));
            return query;
        }

        private IQueryable<TblDatabase> ApplyDatabaseFilters(IQueryable<TblDatabase> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(db => criteria.ServerNames.Any(sn => db.Server.ServerName.Contains(sn)));
            if (criteria.DatabaseNames?.Any() == true)
                query = query.Where(db => criteria.DatabaseNames.Any(dbn => db.DbName.Contains(dbn)));
            return query;
        }

        private IQueryable<TblServerEnv> ApplyServerEnvFilters(IQueryable<TblServerEnv> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerEnvNames?.Any() == true)
                query = query.Where(se => criteria.ServerEnvNames.Any(sen => se.ServerEnvName.Contains(sen)));
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(se => se.tblServers.Any(s => criteria.ServerNames.Any(sn => s.ServerName.Contains(sn))));
            return query;
        }

        private IQueryable<TblServerType> ApplyServerTypeFilters(IQueryable<TblServerType> query, DashboardSearchCriteriaDto criteria)
        {
            if (criteria.ServerTypeNames?.Any() == true)
                query = query.Where(st => criteria.ServerTypeNames.Any(stn => st.ServerTypeName.Contains(stn)));
            if (criteria.ServerNames?.Any() == true)
                query = query.Where(st => st.tblServers.Any(s => criteria.ServerNames.Any(sn => s.ServerName.Contains(sn))));
            return query;
        }
    }
}