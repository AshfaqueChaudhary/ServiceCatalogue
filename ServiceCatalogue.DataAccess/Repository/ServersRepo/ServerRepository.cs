using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Repository.ServersServices;
using ServiceCatalogue.Shared.Response;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ServersRepo
{
    public class ServerRepository : IServerRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ServerRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TblServer> CreateAsync(TblServer server)
        {
            try
            {
                await _dbContext.tblServers.AddAsync(server);
                await _dbContext.SaveChangesAsync();
                return server;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<TblServer?> GetByIdAsync(int id)
        {
            return await _dbContext.tblServers
                .Include(s => s.ServerOSNavigation)
                .Include(s => s.OSVersionNavigation)
                .Include(s => s.ServerEnvNavigation)
                .Include(s => s.ServerTypeNavigation)
                .Include(s => s.OwnerNavigation)
                .Include(s => s.ZoneNavigation)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<TblServer>> GetAllAsync()
        {
            return await _dbContext.tblServers
                .Include(s => s.ServerOSNavigation)
                .Include(s => s.OSVersionNavigation)
                .Include(s => s.ServerEnvNavigation)
                .Include(s => s.ServerTypeNavigation)
                .Include(s => s.OwnerNavigation)
                .Include(s => s.tblDatabases) // إضافة لتحميل قواعد البيانات
                .Include(s => s.ZoneNavigation) // إضافة لتحميل بيانات المنطقة
                .ToListAsync();
        }

        public async Task<TblServer?> UpdateAsync(TblServer server)
        {
            _dbContext.tblServers.Update(server);
            await _dbContext.SaveChangesAsync();
            return server;
        }
        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                // Fetch the server with all related tables
                var server = await _dbContext.tblServers
                    .Include(s => s.tblAccounts)
                    .Include(s => s.tblApplications)
                    .Include(s => s.tblDatabases) // ضروري عشان تحمل قواعد البيانات
                    .Include(s => s.tblDomains)
                    .Include(s => s.ZoneNavigation)
                    .FirstOrDefaultAsync(s => s.Id == id);

                // If the server does not exist
                if (server == null)
                {
                    return Results.Fail("The server does not exist.");
                }

                // Check for related records in all tables and collect table names
                var referencedTables = new List<string>();
                if (server.tblAccounts.Any())
                {
                    referencedTables.Add("Accounts");
                }


                if (server.tblApplications.Any())
                {
                    referencedTables.Add("Applications");
                }
                if (server.tblDatabases.Any())
                {
                    referencedTables.Add("Databases");
                }
                if (server.tblDomains.Any())
                {
                    referencedTables.Add("Domains");
                }



                // If there are referenced tables, return a message listing all of them
                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the server because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                // If no related records, delete the server
                _dbContext.tblServers.Remove(server);
                await _dbContext.SaveChangesAsync();
                return Results.Ok("The server was deleted successfully.");
            }
            catch (Exception ex)
            {
                // If an unexpected error occurs (e.g., database issue)
                return Results.Fail($"An error occurred while deleting the server: {ex.Message}");
            }
        }
        public async Task<TblServer?> GetByNameAsync(string name)
        {
            return await _dbContext.tblServers.FirstOrDefaultAsync(s => s.ServerName == name);
        }

        public async Task<int> GetCountAsync()
        {
            return await _dbContext.tblServers.Where(a => a.IsActive == true).CountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _dbContext.tblServers.CountAsync();
        }
        //public async Task<IEnumerable<TblServer>> SearchAsync(ServerSearchCriteriaDto criteria)
        //{
        //    if (criteria == null)
        //        return new List<TblServer>();

        //    var query = _dbContext.tblServers.Include(s => s.ServerOSNavigation)
        //        .Include(s => s.OSVersionNavigation)
        //        .Include(s => s.ServerEnvNavigation)
        //        .Include(s => s.ServerTypeNavigation)
        //        .Include(s => s.OwnerNavigation).AsQueryable();

        //    if (!string.IsNullOrEmpty(criteria.ServerName))
        //        query = query.Where(s => s.ServerName.Contains(criteria.ServerName));
        //    if (!string.IsNullOrEmpty(criteria.ServerIP))
        //        query = query.Where(s => s.ServerIP.Contains(criteria.ServerIP));
        //    if (criteria.ServerType.HasValue)
        //        query = query.Where(s => s.ServerType == criteria.ServerType.Value);
        //    if (criteria.Owner.HasValue)
        //        query = query.Where(s => s.Owner == criteria.Owner.Value);
        //    if (criteria.ServerOS.HasValue)
        //        query = query.Where(s => s.ServerOS == criteria.ServerOS.Value);
        //    if (criteria.OSVersion.HasValue)
        //        query = query.Where(s => s.OSVersion == criteria.OSVersion.Value);
        //    if (criteria.ServerEnv.HasValue)
        //        query = query.Where(s => s.ServerEnv == criteria.ServerEnv.Value);
        //    if (!string.IsNullOrWhiteSpace(criteria.Description))
        //        query = query.Where(s => s.Description != null && s.Description.Contains(criteria.Description));
        //    if (criteria.IsActive.HasValue)
        //        query = query.Where(s => s.IsActive == criteria.IsActive.Value);

        //    return await query.ToListAsync();
        //}

        //ashfaque new search method
        public async Task<IEnumerable<TblServer>> SearchAsync(ServerSearchCriteriaDto criteria)
        {
            try
            {
                var query = _dbContext.tblServers.Include(s => s.ServerOSNavigation)

                    .Include(s => s.OSVersionNavigation)
                    .Include(s => s.ServerEnvNavigation)
                    .Include(s => s.ServerTypeNavigation)
                    .Include(s => s.OwnerNavigation)
                    .Include(s => s.ZoneNavigation)
                    .AsQueryable();

                // Apply filters with null safety
                if (!string.IsNullOrEmpty(criteria?.ServerName))
                    query = query.Where(s => s.ServerName.Contains(criteria.ServerName));

                if (!string.IsNullOrEmpty(criteria?.ServerIP))
                    query = query.Where(s => s.ServerIP != null && s.ServerIP.Contains(criteria.ServerIP));

                if (criteria?.ServerOSId.HasValue == true)
                    query = query.Where(s => s.ServerOS == criteria.ServerOSId.Value);

                if (criteria?.ServerOSVerId.HasValue == true)
                    query = query.Where(s => s.OSVersion == criteria.ServerOSVerId.Value);

                if (criteria?.ServerEnvId.HasValue == true)
                    query = query.Where(s => s.ServerEnv == criteria.ServerEnvId.Value);

                if (criteria?.ServerTypeId.HasValue == true)
                    query = query.Where(s => s.ServerType == criteria.ServerTypeId.Value);

                if (criteria?.ServerOwnerId.HasValue == true)
                    query = query.Where(s => s.Owner == criteria.ServerOwnerId.Value);

                if (criteria?.ServerZoneId.HasValue == true)
                    query = query.Where(s => s.Zone == criteria.ServerZoneId.Value);

                if (criteria?.IsActive.HasValue == true)
                    query = query.Where(s => s.IsActive == criteria.IsActive.Value);

                if (!string.IsNullOrEmpty(criteria?.Description))
                    query = query.Where(s => s.Description != null && s.Description.Contains(criteria.Description));

                // Search by related entity names
                //if (!string.IsNullOrEmpty(criteria?.OSName))
                //    query = query.Where(s => s.ServerOs != null && s.ServerOs.ServerOsname.Contains(criteria.OSName));

                //if (!string.IsNullOrEmpty(criteria?.OwnerName))
                //    query = query.Where(s => s.ServerOwner != null && s.ServerOwner.ServerOwnerName.Contains(criteria.OwnerName));

                //if (!string.IsNullOrEmpty(criteria?.EnvName))
                //    query = query.Where(s => s.ServerEnv != null && s.ServerEnv.ServerEnvName.Contains(criteria.EnvName));

                //if (!string.IsNullOrEmpty(criteria?.TypeName))
                //    query = query.Where(s => s.ServerType != null && s.ServerType.ServerTypeName.Contains(criteria.TypeName));

                var result = await query.ToListAsync();
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error searching servers with criteria: {ex.Message}", ex);
            }
        }
        //ashfaque new search method

    }
}