using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ApiEndpointDtos;
using ServiceCatalogue.DataAccess.Repository.ApiEndpointRepo;
using ServiceCatalogue.Shared.Response;


namespace ServiceCatalogue.Business.Services.ApiEndpointServices
{
    public class ApiEndpointService : IApiEndpointService
    {
        private readonly IApiEndpointRepository _repository;

        public ApiEndpointService(IApiEndpointRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiEndpointReadDto> CreateAsync(ApiEndpointCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.EndpointName))
                throw new ArgumentException("Endpoint Name is required.");

            if (string.IsNullOrWhiteSpace(dto.EndpointPath))
                throw new ArgumentException("Endpoint Path is required.");

            if (string.IsNullOrWhiteSpace(dto.HttpMethod))
                throw new ArgumentException("HTTP Method is required.");

            var entity = new TblApiEndpoint
            {
                EndpointName = dto.EndpointName.Trim(),
                EndpointPath = dto.EndpointPath.Trim(),
                HttpMethod = dto.HttpMethod.Trim().ToUpper(),
                Description = dto.Description?.Trim(),
                ControllerName = dto.ControllerName?.Trim(),
                ActionName = dto.ActionName?.Trim(),
                IsActive = dto.IsActive,
                ApplicationId = dto.ApplicationId,
                CreatedBy = dto.CreatedBy
            };

            await _repository.AddAsync(entity);
            return await GetByIdAsync(entity.Id) ?? throw new InvalidOperationException("Failed to retrieve created endpoint");
        }

        public async Task UpdateAsync(ApiEndpointUpdateDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
                throw new KeyNotFoundException($"API Endpoint with Id {dto.Id} not found.");

            if (string.IsNullOrWhiteSpace(dto.EndpointName))
                throw new ArgumentException("Endpoint Name is required.");

            if (string.IsNullOrWhiteSpace(dto.EndpointPath))
                throw new ArgumentException("Endpoint Path is required.");

            if (string.IsNullOrWhiteSpace(dto.HttpMethod))
                throw new ArgumentException("HTTP Method is required.");

            entity.EndpointName = dto.EndpointName.Trim();
            entity.EndpointPath = dto.EndpointPath.Trim();
            entity.HttpMethod = dto.HttpMethod.Trim().ToUpper();
            entity.Description = dto.Description?.Trim();
            entity.ControllerName = dto.ControllerName?.Trim();
            entity.ActionName = dto.ActionName?.Trim();
            entity.IsActive = dto.IsActive;
            entity.ApplicationId = dto.ApplicationId;
            entity.LastUpdatedBy = dto.LastUpdatedBy;

            await _repository.UpdateAsync(entity);
        }

        public async Task<Results> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<ApiEndpointReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            return new ApiEndpointReadDto
            {
                Id = entity.Id,
                EndpointName = entity.EndpointName,
                EndpointPath = entity.EndpointPath,
                HttpMethod = entity.HttpMethod,
                Description = entity.Description,
                ControllerName = entity.ControllerName,
                ActionName = entity.ActionName,
                IsActive = entity.IsActive,
                ApplicationId = entity.ApplicationId,
                ApplicationName = entity.Application?.AppName ?? "Unknown",
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                LastUpdatedBy = entity.LastUpdatedBy,
                LastUpdatedDate = entity.LastUpdatedDate
            };
        }

        public async Task<IEnumerable<ApiEndpointReadDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(entity => new ApiEndpointReadDto
            {
                Id = entity.Id,
                EndpointName = entity.EndpointName,
                EndpointPath = entity.EndpointPath,
                HttpMethod = entity.HttpMethod,
                Description = entity.Description,
                ControllerName = entity.ControllerName,
                ActionName = entity.ActionName,
                IsActive = entity.IsActive,
                ApplicationId = entity.ApplicationId,
                ApplicationName = entity.Application?.AppName ?? "Unknown",
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                LastUpdatedBy = entity.LastUpdatedBy,
                LastUpdatedDate = entity.LastUpdatedDate
            });
        }

        public async Task<IEnumerable<ApiEndpointReadDto>> GetByApplicationIdAsync(int applicationId)
        {
            var entities = await _repository.GetByApplicationIdAsync(applicationId);
            return entities.Select(entity => new ApiEndpointReadDto
            {
                Id = entity.Id,
                EndpointName = entity.EndpointName,
                EndpointPath = entity.EndpointPath,
                HttpMethod = entity.HttpMethod,
                Description = entity.Description,
                ControllerName = entity.ControllerName,
                ActionName = entity.ActionName,
                IsActive = entity.IsActive,
                ApplicationId = entity.ApplicationId,
                ApplicationName = entity.Application?.AppName ?? "Unknown",
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                LastUpdatedBy = entity.LastUpdatedBy,
                LastUpdatedDate = entity.LastUpdatedDate
            });
        }

        public async Task<IEnumerable<ApiEndpointReadDto>> SearchAsync(
            string? endpointName = null,
            string? endpointPath = null,
            string? httpMethod = null,
            string? controllerName = null,
            string? actionName = null,
            string? description = null,
            int? applicationId = null,
            bool? isActive = null)
        {
            var entities = await _repository.SearchAsync(
                endpointName, endpointPath, httpMethod, controllerName,
                actionName, description, applicationId, isActive);

            return entities.Select(entity => new ApiEndpointReadDto
            {
                Id = entity.Id,
                EndpointName = entity.EndpointName,
                EndpointPath = entity.EndpointPath,
                HttpMethod = entity.HttpMethod,
                Description = entity.Description,
                ControllerName = entity.ControllerName,
                ActionName = entity.ActionName,
                IsActive = entity.IsActive,
                ApplicationId = entity.ApplicationId,
                ApplicationName = entity.Application?.AppName ?? "Unknown",
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                LastUpdatedBy = entity.LastUpdatedBy,
                LastUpdatedDate = entity.LastUpdatedDate
            });
        }

        public async Task<int> GetCountAsync()
        {
            return await _repository.GetCountAsync();
        }
    }
}