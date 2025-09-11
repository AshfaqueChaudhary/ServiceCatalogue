using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.DBObjectTypeRepo
{
    public class TblDBObjectTypeRepository : ITblDBObjectTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public TblDBObjectTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TblDBObjectType> CreateAsync(TblDBObjectType entity)
        {
            await _context.tblDBObjectTypes.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TblDBObjectType> UpdateAsync(TblDBObjectType entity)
        {
            _context.tblDBObjectTypes.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var entity = await _context.tblDBObjectTypes.FindAsync(id);
                if (entity == null)
                {
                    return Results.Fail("DB Object Type not found");
                }

                // Check if there are any DB objects using this type
                var dbObjectsCount = await _context.tblDBObjects.CountAsync(o => o.ObjectTypeId == id);
                if (dbObjectsCount > 0)
                {
                    return Results.Fail($"Cannot delete DB Object Type '{entity.ObjectTypeName}' because it is being used by {dbObjectsCount} database object(s).");
                }

                _context.tblDBObjectTypes.Remove(entity);
                await _context.SaveChangesAsync();
                return Results.Ok("DB Object Type deleted successfully");
            }
            catch (Exception ex)
            {
                return Results.Fail($"Error deleting DB Object Type: {ex.Message}");
            }
        }

        public async Task<TblDBObjectType?> GetByIdAsync(int id)
        {
            return await _context.tblDBObjectTypes.FindAsync(id);
        }

        public async Task<IEnumerable<TblDBObjectType>> GetAllAsync()
        {
            return await _context.tblDBObjectTypes.ToListAsync();
        }

        public async Task<TblDBObjectType?> GetByNameAsync(string name)
        {
            return await _context.tblDBObjectTypes
                .FirstOrDefaultAsync(x => x.ObjectTypeName == name);
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.tblDBObjectTypes.CountAsync();
        }

        public async Task<IEnumerable<TblDBObjectType>> SearchByKeywordAsync(string keyword)
        {
            return await _context.tblDBObjectTypes
                .Where(x => x.ObjectTypeName.Contains(keyword) ||
                           (x.Description != null && x.Description.Contains(keyword)))
                .ToListAsync();
        }
    }
}
