using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.DataAccess.Repository.DBObjectRepo
{
    public class TblDBObjectRepository : ITblDBObjectRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TblDBObjectRepository> _logger;

        public TblDBObjectRepository(ApplicationDbContext context, ILogger<TblDBObjectRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TblDBObject> CreateAsync(TblDBObject entity)
        {
            await _context.tblDBObjects.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TblDBObject> UpdateAsync(TblDBObject entity)
        {
            _context.tblDBObjects.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var entity = await _context.tblDBObjects.FindAsync(id);
                if (entity == null)
                {
                    return Results.Fail("DB Object not found");
                }

                _context.tblDBObjects.Remove(entity);
                await _context.SaveChangesAsync();
                return Results.Ok("DB Object deleted successfully");
            }
            catch (Exception ex)
            {
                return Results.Fail($"Error deleting DB Object: {ex.Message}");
            }
        }

        public async Task<TblDBObject?> GetByIdAsync(int id)
        {
            return await _context.tblDBObjects
                .Include(d => d.Database)
                .Include(d => d.Application)
                .Include(d => d.ObjectTypeNavigation)  // Include ObjectType navigation
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<TblDBObject>> GetAllAsync()
        {
            return await _context.tblDBObjects
                .Include(d => d.Database)
                .Include(d => d.Application)
                .Include(d => d.ObjectTypeNavigation)  // Include ObjectType navigation
                .ToListAsync();
        }

        public async Task<IEnumerable<TblDBObject>> GetByApplicationIdAsync(int applicationId)
        {
            return await _context.tblDBObjects
                .Include(d => d.Database)
                .Include(d => d.Application)
                .Include(d => d.ObjectTypeNavigation)  // Include ObjectType navigation
                .Where(x => x.ApplicationId == applicationId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TblDBObject>> GetByDatabaseIdAsync(int databaseId)
        {
            return await _context.tblDBObjects
                .Include(d => d.Database)
                .Include(d => d.Application)
                .Include(d => d.ObjectTypeNavigation)  // Include ObjectType navigation
                .Where(x => x.DatabaseId == databaseId)
                .ToListAsync();
        }

        public async Task<IEnumerable<TblDBObject>> SearchAsync(string? objectName, int? objectTypeId, int? databaseId, int? applicationId, string? schema, string? description, bool? isActive)
        {
            var query = _context.tblDBObjects
                .Include(d => d.Database)
                .Include(d => d.Application)
                .Include(d => d.ObjectTypeNavigation)  // Include ObjectType navigation
                .AsQueryable();

            if (!string.IsNullOrEmpty(objectName))
                query = query.Where(x => x.ObjectName.Contains(objectName));

            if (objectTypeId.HasValue)
                query = query.Where(x => x.ObjectTypeId == objectTypeId.Value);

            if (databaseId.HasValue)
                query = query.Where(x => x.DatabaseId == databaseId.Value);

            if (applicationId.HasValue)
                query = query.Where(x => x.ApplicationId == applicationId.Value);

            if (!string.IsNullOrEmpty(schema))
                query = query.Where(x => x.Schema != null && x.Schema.Contains(schema));

            if (!string.IsNullOrEmpty(description))
                query = query.Where(x => x.Description != null && x.Description.Contains(description));

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            return await query.ToListAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.tblDBObjects.Where(a => a.IsActive == true).CountAsync();
        }

        public async Task<TblDBObject?> GetByNameAsync(string name)
        {
            return await _context.tblDBObjects
                .Include(d => d.Database)
                .Include(d => d.Application)
                .Include(d => d.ObjectTypeNavigation)  // Include ObjectType navigation
                .FirstOrDefaultAsync(x => x.ObjectName == name);
        }
    }
}