using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Models;
using ServiceCatalogue.Shared.Search;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.PageRepo
{
    public class PageRepository : IPageRepository
    {
        private readonly ApplicationDbContext _context;

        public PageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Page>> GetAllPagesAsync()
        {
            return await _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Include(p => p.UserPagePermissions)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Page?> GetPageByIdAsync(int id)
        {
            return await _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Include(p => p.UserPagePermissions)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Page> CreatePageAsync(Page page)
        {
            await _context.Pages.AddAsync(page);
            await _context.SaveChangesAsync();
            return page;
        }

        public async Task UpdatePageAsync(Page page)
        {
            _context.Pages.Update(page);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePageAsync(int id)
        {
            var page = await _context.Pages.FindAsync(id);
            if (page != null)
            {
                _context.Pages.Remove(page);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> PageExistsAsync(string pageName, int? excludeId = null)
        {
            var query = _context.Pages.Where(p => p.PageName == pageName);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<int> GetPagesCountAsync()
        {
            return await _context.Pages.CountAsync();
        }

        public async Task<IEnumerable<Page>> GetMainMenuPagesAsync()
        {
            return await _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Where(p => p.IsMainMenu && p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<Page>> GetSettingsMenuPagesAsync()
        {
            return await _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Where(p => !p.IsMainMenu && p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<Page>> GetPagesByControllerAsync(string controller)
        {
            return await _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Where(p => p.Controller == controller && p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<Page>> GetChildPagesAsync(int parentPageId)
        {
            return await _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Where(p => p.ParentPageId == parentPageId && p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<bool> HasPermissionsAsync(int pageId)
        {
            return await _context.UserPagePermissions
                .AnyAsync(upp => upp.PageId == pageId);
        }
        public async Task<IEnumerable<Page>> SearchPagesAsync(PageSearchCriteriaDto criteria)
        {
            if (criteria == null)
                return new List<Page>();

            var query = _context.Pages
                .Include(p => p.ParentPage)
                .Include(p => p.ChildPages)
                .Include(p => p.UserPagePermissions)
                .AsQueryable();

            if (!string.IsNullOrEmpty(criteria.PageName))
            {
                query = query.Where(p => p.PageName.Contains(criteria.PageName));
            }

            if (!string.IsNullOrEmpty(criteria.PageController))
            {
                query = query.Where(p => p.Controller.Contains(criteria.PageController));
            }

            if (!string.IsNullOrEmpty(criteria.PageAction))
            {
                query = query.Where(p => p.Action.Contains(criteria.PageAction));
            }

            if (!string.IsNullOrEmpty(criteria.ParentPage))
            {
                query = query.Where(p => p.ParentPage != null &&
                                        p.ParentPage.PageName.Contains(criteria.ParentPage));
            }

            if (criteria.ParentPageId.HasValue)
            {
                query = query.Where(p => p.ParentPageId == criteria.ParentPageId.Value);
            }

            if (criteria.IsMainMenu.HasValue)
            {
                query = query.Where(p => p.IsMainMenu == criteria.IsMainMenu.Value);
            }

            if (criteria.IsActive.HasValue)
            {
                query = query.Where(p => p.IsActive == criteria.IsActive.Value);
            }

            if (!string.IsNullOrEmpty(criteria.Description))
            {
                query = query.Where(p => p.Description != null &&
                                        p.Description.Contains(criteria.Description));
            }

            if (!string.IsNullOrEmpty(criteria.IconClass))
            {
                query = query.Where(p => p.IconClass != null &&
                                        p.IconClass.Contains(criteria.IconClass));
            }

            return await query
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }
    }
}