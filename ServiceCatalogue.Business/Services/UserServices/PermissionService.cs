using ServiceCatalogue.Business.Dtos.UserPagePermissionDtos;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.DataAccess.Repository.UserPagePermissionRepo;
using ServiceCatalogue.DataAccess.Repository.UserRepo;

namespace ServiceCatalogue.Business.Services.UserServices
{
    public class PermissionService : IPermissionService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserPagePermissionRepository _userPagePermissionRepository;

        public PermissionService(IUserRepository userRepository, IUserPagePermissionRepository userPagePermissionRepository)
        {
            _userRepository = userRepository;
            _userPagePermissionRepository = userPagePermissionRepository;
        }

        public async Task<bool> CanUserViewPageAsync(int userId, string controller, string action)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null || !user.Valid.GetValueOrDefault()) return false;

            var permissions = await GetUserPagePermissionsAsync(userId, controller, action);
            return permissions.Any(p => p.CanView && p.IsActive);
        }

        public async Task<bool> CanUserCreateAsync(int userId, string controller, string action)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null || !user.Valid.GetValueOrDefault()) return false;

            var permissions = await GetUserPagePermissionsAsync(userId, controller, action);
            return permissions.Any(p => p.CanCreate && p.IsActive);
        }

        public async Task<bool> CanUserEditAsync(int userId, string controller, string action)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null || !user.Valid.GetValueOrDefault()) return false;

            var permissions = await GetUserPagePermissionsAsync(userId, controller, action);
            return permissions.Any(p => p.CanEdit && p.IsActive);
        }

        public async Task<bool> CanUserDeleteAsync(int userId, string controller, string action)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null || !user.Valid.GetValueOrDefault()) return false;

            var permissions = await GetUserPagePermissionsAsync(userId, controller, action);
            return permissions.Any(p => p.CanDelete && p.IsActive);
        }

        public async Task<List<UserPagePermissionReadDto>> GetUserPermissionsAsync(int userId)
        {
            var permissions = await _userPagePermissionRepository.GetPermissionsByUserAsync(userId);
            return permissions.Select(p => new UserPagePermissionReadDto
            {
                Id = p.Id,
                UserId = p.UserId,
                UserTypeId = p.UserTypeId,
                PageId = p.PageId,
                CanView = p.CanView,
                CanCreate = p.CanCreate,
                CanEdit = p.CanEdit,
                CanDelete = p.CanDelete,
                IsActive = p.IsActive,
                PageName = p.Page?.PageName ?? "",
                Controller = p.Page?.Controller ?? "",
                Action = p.Page?.Action ?? ""
            }).ToList();
        }

        public async Task<List<string>> GetUserAccessiblePagesAsync(int userId)
        {
            var permissions = await GetUserPermissionsAsync(userId);
            return permissions.Where(p => p.CanView && p.IsActive)
                           .Select(p => $"{p.Controller}/{p.Action}")
                           .Distinct()
                           .ToList();
        }

        private async Task<List<UserPagePermission>> GetUserPagePermissionsAsync(int userId, string controller, string action)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) return new List<UserPagePermission>();

            var permissions = await _userPagePermissionRepository.GetPermissionsByUserAsync(userId);

            // Filter by controller and action
            return permissions.Where(p =>
                p.Page != null &&
                p.Page.Controller.Equals(controller, StringComparison.OrdinalIgnoreCase) &&
                p.Page.Action.Equals(action, StringComparison.OrdinalIgnoreCase) &&
                p.IsActive).ToList();
        }
    }
}