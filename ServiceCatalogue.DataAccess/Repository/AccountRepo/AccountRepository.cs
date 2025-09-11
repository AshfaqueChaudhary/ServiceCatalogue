using ServiceCatalogue.Api.Models;
using ServiceCatalogue.DataAccess.Repository.AccountRepo;
using ServiceCatalogue.Shared.Search;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ServiceCatalogue.DataAccess.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TtblAccount> AddAsync(TtblAccount account)
        {
            await _context.tblAccounts.AddAsync(account);
            await _context.SaveChangesAsync();
            return account;
        }

        public async Task UpdateAsync(TtblAccount account)
        {
            _context.tblAccounts.Update(account);
            await _context.SaveChangesAsync();
        }

        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var account = await _context.tblAccounts
                    .Include(a => a.ConfigurationSettings)
                    .Include(a => a.Application)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (account == null)
                {
                    return Results.Fail("The account does not exist.");
                }

                var referencedTables = new List<string>();
                if (account.ConfigurationSettings != null && account.ConfigurationSettings.Any())
                {
                    referencedTables.Add("ConfigurationSettings");
                }
                if (account.Application != null)
                {
                    referencedTables.Add("Applications");
                }

                if (referencedTables.Any())
                {
                    string tablesList = string.Join(" and ", referencedTables);
                    return Results.Fail($"Cannot delete the account because it is referenced in the {tablesList} table{(referencedTables.Count > 1 ? "s" : "")}.");
                }

                _context.tblAccounts.Remove(account);
                await _context.SaveChangesAsync();
                return Results.Ok("The account was deleted successfully.");
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the account: {ex.Message}");
            }
        }

        public async Task<TtblAccount> GetByIdAsync(int id)
        {
            return await _context.tblAccounts
                .Include(a => a.Server)
                .Include(a => a.Application)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<TtblAccount> GetByNameAsync(string name)
        {
            return await _context.tblAccounts
                .Include(a => a.Server)
                .Include(a => a.Application)
                .FirstOrDefaultAsync(a => a.Name == name);
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.tblAccounts.Where(a => a.IsActive == true).CountAsync();
        }

        public async Task<int> GetCountsAsync()
        {
            return await _context.tblAccounts.CountAsync();
        }

        public async Task<bool> AnyAsync(Func<TtblAccount, bool> predicate)
        {
            return await Task.FromResult(_context.tblAccounts.Any(predicate));
        }

        public async Task<IEnumerable<TtblAccount>> GetAllAsync()
        {
            return await _context.tblAccounts
                .Include(a => a.Server)
                .Include(a => a.Application)
                .ToListAsync();
        }

        public async Task<IEnumerable<TtblAccount>> SearchAsyncByKey(Expression<Func<TtblAccount, bool>> predicate)
        {
            return await _context.tblAccounts
                .Include(a => a.Server)
                .Include(a => a.Application)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<IEnumerable<TtblAccount>> SearchAsync(AccountSearchCriteriaDto criteria)
        {
            var query = _context.tblAccounts
                .Include(a => a.Server)
                .Include(a => a.Application)
                .AsQueryable();

            if (!string.IsNullOrEmpty(criteria.Name))
            {
                query = query.Where(a => a.Name.Contains(criteria.Name));
            }

            if (!string.IsNullOrEmpty(criteria.Description))
            {
                query = query.Where(a => a.Description != null && a.Description.Contains(criteria.Description));
            }

            if (criteria.ServerId.HasValue)
            {
                query = query.Where(a => a.ServerId == criteria.ServerId.Value);
            }

            if (criteria.ApplicationId.HasValue)
            {
                query = query.Where(a => a.ApplicationId == criteria.ApplicationId.Value);
            }

            if (criteria.IsActive.HasValue)
            {
                query = query.Where(a => a.IsActive == criteria.IsActive.Value);
            }

            return await query.ToListAsync();
        }
    }
}