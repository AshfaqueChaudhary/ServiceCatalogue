using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;
using Microsoft.EntityFrameworkCore;

namespace ServiceCatalogue.DataAccess.Repository.ApiEndpointRepo
{
    public class ApiEndpointRepository : IApiEndpointRepository
    {
        private readonly ApplicationDbContext _context;

        public ApiEndpointRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TblApiEndpoint entity)
        {
            entity.CreatedDate = DateTime.Now;
            await _context.tblApiEndpoints.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TblApiEndpoint entity)
        {
            entity.LastUpdatedDate = DateTime.Now;
            _context.tblApiEndpoints.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Results> DeleteAsync(int id)
        {
            var entity = await _context.tblApiEndpoints.FindAsync(id);
            if (entity == null)
            {
                return Results.Fail($"API Endpoint does not exist");
            }

            try
            {
                _context.tblApiEndpoints.Remove(entity);
                await _context.SaveChangesAsync();
                return Results.Ok("Emdpoint Deleted Successfully");
            }
            catch (Exception ex)
            {
                return Results.Fail($"Failed to delete API Endpoint: {ex.Message}");
            }
        }

        public async Task<TblApiEndpoint?> GetByIdAsync(int id)
        {
            return await _context.tblApiEndpoints
                .Include(e => e.Application)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<TblApiEndpoint>> GetAllAsync()
        {
            return await _context.tblApiEndpoints
                .Include(e => e.Application)
                .OrderBy(e => e.EndpointName)
                .ToListAsync();
        }

        public async Task<IEnumerable<TblApiEndpoint>> GetByApplicationIdAsync(int applicationId)
        {
            return await _context.tblApiEndpoints
                .Include(e => e.Application)
                .Where(e => e.ApplicationId == applicationId)
                .OrderBy(e => e.EndpointName)
                .ToListAsync();
        }

        public async Task<IEnumerable<TblApiEndpoint>> SearchAsync(
            string? endpointName = null,
            string? endpointPath = null,
            string? httpMethod = null,
            string? controllerName = null,
            string? actionName = null,
            string? description = null,
            int? applicationId = null,
            bool? isActive = null)
        {
            var query = _context.tblApiEndpoints
                .Include(e => e.Application)
                .AsQueryable();

            if (!string.IsNullOrEmpty(endpointName))
                query = query.Where(e => e.EndpointName.Contains(endpointName));

            if (!string.IsNullOrEmpty(endpointPath))
                query = query.Where(e => e.EndpointPath.Contains(endpointPath));

            if (!string.IsNullOrEmpty(httpMethod))
                query = query.Where(e => e.HttpMethod.Contains(httpMethod));

            if (!string.IsNullOrEmpty(controllerName))
                query = query.Where(e => e.ControllerName != null && e.ControllerName.Contains(controllerName));

            if (!string.IsNullOrEmpty(actionName))
                query = query.Where(e => e.ActionName != null && e.ActionName.Contains(actionName));

            if (!string.IsNullOrEmpty(description))
                query = query.Where(e => e.Description != null && e.Description.Contains(description));

            if (applicationId.HasValue)
                query = query.Where(e => e.ApplicationId == applicationId.Value);

            if (isActive.HasValue)
                query = query.Where(e => e.IsActive == isActive.Value);

            return await query
                .OrderBy(e => e.EndpointName)
                .ToListAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.tblApiEndpoints.CountAsync();
        }
    }
}