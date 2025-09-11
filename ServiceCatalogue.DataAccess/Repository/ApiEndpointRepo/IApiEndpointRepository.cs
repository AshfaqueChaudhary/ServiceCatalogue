using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.DataAccess.Repository.ApiEndpointRepo
{
    public interface IApiEndpointRepository
    {
        Task AddAsync(TblApiEndpoint entity);
        Task UpdateAsync(TblApiEndpoint entity);
        Task<Results> DeleteAsync(int id);
        Task<TblApiEndpoint?> GetByIdAsync(int id);
        Task<IEnumerable<TblApiEndpoint>> GetAllAsync();
        Task<IEnumerable<TblApiEndpoint>> GetByApplicationIdAsync(int applicationId);
        Task<IEnumerable<TblApiEndpoint>> SearchAsync(
            string? endpointName = null,
            string? endpointPath = null,
            string? httpMethod = null,
            string? controllerName = null,
            string? actionName = null,
            string? description = null,
            int? applicationId = null,
            bool? isActive = null);
        Task<int> GetCountAsync();
    }
}