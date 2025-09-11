using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.UserTypeRepo
{
    public class UserTypeRepository : IUserTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public UserTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserType>> GetAllAsync()
        {
            return await _context.UserTypes
                //.Where(ut => ut.IsActive)
                .OrderBy(ut => ut.TypeName)
                .ToListAsync();
        }

        public async Task<UserType?> GetByIdAsync(int id)
        {
            return await _context.UserTypes
                .Include(ut => ut.Users)
                .FirstOrDefaultAsync(ut => ut.Id == id);
        }

        public async Task<UserType> AddAsync(UserType userType)
        {
            await _context.UserTypes.AddAsync(userType);
            await _context.SaveChangesAsync();
            return userType;
        }

        public async Task UpdateAsync(UserType userType)
        {
            _context.UserTypes.Update(userType);
            await _context.SaveChangesAsync();
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var userType = await _context.UserTypes
                    .Include(ut => ut.Users)
                    .Include(ut => ut.UserPagePermissions)
                    .FirstOrDefaultAsync(ut => ut.Id == id);

                if (userType == null)
                {
                    return Results.Fail("User type does not exist.");
                }

                // Check if there are users assigned to this type
                if (userType.Users != null && userType.Users.Any())
                {
                    return Results.Fail($"Cannot delete user type '{userType.TypeName}' because it has {userType.Users.Count} user(s) assigned to it.");
                }

                // Remove related permissions first
                if (userType.UserPagePermissions != null && userType.UserPagePermissions.Any())
                {
                    _context.UserPagePermissions.RemoveRange(userType.UserPagePermissions);
                }

                _context.UserTypes.Remove(userType);
                await _context.SaveChangesAsync();
                return Results.Ok("User type was deleted successfully.");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the user type: {ex.Message}");
            }
        }

        public async Task<bool> ExistsAsync(string typeName, int? excludeId = null)
        {
            var query = _context.UserTypes.Where(ut => ut.TypeName == typeName);

            if (excludeId.HasValue)
            {
                query = query.Where(ut => ut.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.UserTypes.Where(ut => ut.IsActive).CountAsync();
        }
    }
}