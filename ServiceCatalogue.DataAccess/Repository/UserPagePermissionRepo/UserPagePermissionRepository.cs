using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.UserPagePermissionRepo
{
    public class UserPagePermissionRepository : IUserPagePermissionRepository
    {
        private readonly ApplicationDbContext _context;

        public UserPagePermissionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserPagePermission>> GetAllPermissionsAsync()
        {
            return await _context.UserPagePermissions
                .Include(upp => upp.User)
                .Include(upp => upp.UserType)
                .Include(upp => upp.Page)
                .ToListAsync();
        }

        public async Task<UserPagePermission?> GetPermissionByIdAsync(int id)
        {
            return await _context.UserPagePermissions
                .Include(upp => upp.User)
                .Include(upp => upp.UserType)
                .Include(upp => upp.Page)
                .FirstOrDefaultAsync(upp => upp.Id == id);
        }

        public async Task<IEnumerable<UserPagePermission>> GetPermissionsByUserTypeAsync(int userTypeId)
        {
            return await _context.UserPagePermissions
                .Include(upp => upp.User)
                .Include(upp => upp.UserType)
                .Include(upp => upp.Page)
                .Where(upp => upp.UserTypeId == userTypeId && upp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserPagePermission>> GetPermissionsByPageAsync(int pageId)
        {
            return await _context.UserPagePermissions
                .Include(upp => upp.User)
                .Include(upp => upp.UserType)
                .Include(upp => upp.Page)
                .Where(upp => upp.PageId == pageId && upp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserPagePermission>> GetPermissionsByUserAsync(int userId)
        {
            return await _context.UserPagePermissions
                .Include(upp => upp.User)
                .Include(upp => upp.UserType)
                .Include(upp => upp.Page)
                .Where(upp => upp.UserId == userId && upp.IsActive)
                .ToListAsync();
        }

        public async Task<UserPagePermission> CreatePermissionAsync(UserPagePermission permission)
        {
            await _context.UserPagePermissions.AddAsync(permission);
            await _context.SaveChangesAsync();
            return permission;
        }

        public async Task UpdatePermissionAsync(UserPagePermission permission)
        {
            _context.UserPagePermissions.Update(permission);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePermissionAsync(int id)
        {
            var permission = await _context.UserPagePermissions.FindAsync(id);
            if (permission != null)
            {
                _context.UserPagePermissions.Remove(permission);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeletePermissionsByUserTypeAsync(int userTypeId)
        {
            var permissions = await _context.UserPagePermissions
                .Where(upp => upp.UserTypeId == userTypeId)
                .ToListAsync();

            if (permissions.Any())
            {
                _context.UserPagePermissions.RemoveRange(permissions);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeletePermissionsByUserAsync(int userId)
        {
            var permissions = await _context.UserPagePermissions
                .Where(upp => upp.UserId == userId)
                .ToListAsync();

            if (permissions.Any())
            {
                _context.UserPagePermissions.RemoveRange(permissions);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> PermissionExistsAsync(int? userId, int? userTypeId, int pageId)
        {
            return await _context.UserPagePermissions
                .AnyAsync(upp => upp.UserId == userId && upp.UserTypeId == userTypeId && upp.PageId == pageId);
        }

        /// <summary>
        /// FOR SIDEBAR & PAGE ACCESS: Only checks if record exists (ignores all columns)
        /// </summary>
        public async Task<bool> HasAccessPermissionAsync(int? userId, int? userTypeId, int pageId)
        {
            Console.WriteLine($"REPOSITORY: HasAccessPermissionAsync called with UserId={userId}, UserTypeId={userTypeId}, PageId={pageId}");

            // If we have both userId and userTypeId, check user-specific first, then fall back to user-type
            if (userId.HasValue && userTypeId.HasValue)
            {
                Console.WriteLine($"REPOSITORY: Both parameters provided - checking user-specific record first");
                
                // Check if user has ANY record for this page
                var userSpecificExists = await _context.UserPagePermissions
                    .AnyAsync(upp => upp.PageId == pageId && upp.UserId == userId.Value);

                Console.WriteLine($"REPOSITORY: User-specific record exists for UserId {userId} and PageId {pageId}: {userSpecificExists}");
                
                if (userSpecificExists)
                {
                    return true; // User has a record = access granted
                }
                
                Console.WriteLine($"REPOSITORY: No user-specific record found, checking user-type records for UserTypeId {userTypeId}");
                
                // No user-specific record found, fall back to user-type records
                var userTypeExists = await _context.UserPagePermissions
                    .AnyAsync(upp => upp.PageId == pageId && upp.UserTypeId == userTypeId.Value);

                Console.WriteLine($"REPOSITORY: User-type record exists for UserTypeId {userTypeId} and PageId {pageId}: {userTypeExists}");
                return userTypeExists; // Record exists = access granted
            }

            // Single parameter check - just check if any record exists for PageId
            var query = _context.UserPagePermissions
                .Where(upp => upp.PageId == pageId);

            if (userId.HasValue)
            {
                Console.WriteLine($"REPOSITORY: Checking record existence by UserId {userId} only");
                query = query.Where(upp => upp.UserId == userId.Value);
            }
            else if (userTypeId.HasValue)
            {
                Console.WriteLine($"REPOSITORY: Checking record existence by UserTypeId {userTypeId} only");
                query = query.Where(upp => upp.UserTypeId == userTypeId.Value);
            }

            var recordExists = await query.AnyAsync();
            Console.WriteLine($"REPOSITORY: Single parameter record exists: {recordExists}");
            return recordExists;
        }

        /// <summary>
        /// FOR UI ELEMENTS: Checks CanView, CanCreate, CanEdit, CanDelete columns with IsActive filter
        /// </summary>
        public async Task<bool> HasUIPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType)
        {
            Console.WriteLine($"REPOSITORY: HasUIPermissionAsync called with UserId={userId}, UserTypeId={userTypeId}, PageId={pageId}, PermissionType={permissionType}");

            // If we have both userId and userTypeId, check user-specific permissions first, then fall back to user-type
            if (userId.HasValue && userTypeId.HasValue)
            {
                Console.WriteLine($"REPOSITORY: Both UserId and UserTypeId provided, checking user-specific UI permissions first");
                
                // First check if user has specific permissions for this page
                var userSpecificQuery = _context.UserPagePermissions
                    .Where(upp => upp.PageId == pageId && upp.IsActive && upp.UserId == userId.Value);

                bool userSpecificExists = await userSpecificQuery.AnyAsync();
                Console.WriteLine($"REPOSITORY: User-specific UI permissions exist for UserId {userId} and PageId {pageId}: {userSpecificExists}");
                
                if (userSpecificExists)
                {
                    // User has specific permissions, use them
                    var result = permissionType.ToLower() switch
                    {
                        "view" => await userSpecificQuery.AnyAsync(upp => upp.CanView),
                        "create" => await userSpecificQuery.AnyAsync(upp => upp.CanCreate),
                        "edit" => await userSpecificQuery.AnyAsync(upp => upp.CanEdit),
                        "delete" => await userSpecificQuery.AnyAsync(upp => upp.CanDelete),
                        _ => false
                    };
                    Console.WriteLine($"REPOSITORY: Using user-specific UI permissions, result: {result}");
                    return result;
                }
                
                Console.WriteLine($"REPOSITORY: No user-specific UI permissions found, falling back to user-type permissions for UserTypeId {userTypeId}");
                
                // No user-specific permissions found, fall back to user-type permissions
                var userTypeQuery = _context.UserPagePermissions
                    .Where(upp => upp.PageId == pageId && upp.IsActive && upp.UserTypeId == userTypeId.Value);

                var userTypeExists = await userTypeQuery.AnyAsync();
                Console.WriteLine($"REPOSITORY: User-type UI permissions exist for UserTypeId {userTypeId} and PageId {pageId}: {userTypeExists}");

                var fallbackResult = permissionType.ToLower() switch
                {
                    "view" => await userTypeQuery.AnyAsync(upp => upp.CanView),
                    "create" => await userTypeQuery.AnyAsync(upp => upp.CanCreate),
                    "edit" => await userTypeQuery.AnyAsync(upp => upp.CanEdit),
                    "delete" => await userTypeQuery.AnyAsync(upp => upp.CanDelete),
                    _ => false
                };
                Console.WriteLine($"REPOSITORY: User-type UI fallback result: {fallbackResult}");
                return fallbackResult;
            }

            Console.WriteLine($"REPOSITORY: Using original single-parameter UI logic");

            // Original logic for single parameter cases with IsActive filter
            var query = _context.UserPagePermissions
                .Where(upp => upp.PageId == pageId && upp.IsActive);

            if (userId.HasValue)
            {
                Console.WriteLine($"REPOSITORY: Filtering by UserId {userId} only");
                query = query.Where(upp => upp.UserId == userId.Value);
            }
            else if (userTypeId.HasValue)
            {
                Console.WriteLine($"REPOSITORY: Filtering by UserTypeId {userTypeId} only");
                query = query.Where(upp => upp.UserTypeId == userTypeId.Value);
            }

            var finalResult = permissionType.ToLower() switch
            {
                "view" => await query.AnyAsync(upp => upp.CanView),
                "create" => await query.AnyAsync(upp => upp.CanCreate),
                "edit" => await query.AnyAsync(upp => upp.CanEdit),
                "delete" => await query.AnyAsync(upp => upp.CanDelete),
                _ => false
            };

            Console.WriteLine($"REPOSITORY: Final UI result from original logic: {finalResult}");
            return finalResult;
        }

        /// <summary>
        /// LEGACY METHOD: Now routes to appropriate method based on permissionType
        /// </summary>
        public async Task<bool> HasPermissionAsync(int? userId, int? userTypeId, int pageId, string permissionType)
        {
            Console.WriteLine($"REPOSITORY: HasPermissionAsync (LEGACY) called with UserId={userId}, UserTypeId={userTypeId}, PageId={pageId}, PermissionType={permissionType}");

            // Route to appropriate method based on permission type
            if (permissionType?.ToLower() == "access" || permissionType?.ToLower() == "sidebar")
            {
                Console.WriteLine($"REPOSITORY: Routing to HasAccessPermissionAsync for {permissionType}");
                return await HasAccessPermissionAsync(userId, userTypeId, pageId);
            }
            else
            {
                Console.WriteLine($"REPOSITORY: Routing to HasUIPermissionAsync for {permissionType}");
                return await HasUIPermissionAsync(userId, userTypeId, pageId, permissionType);
            }
        }

        public async Task<int> GetPermissionsCountAsync()
        {
            return await _context.UserPagePermissions.CountAsync();
        }
    }
}