using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerOsDtos;
using ServiceCatalogue.DataAccess.Repository.ServerOsRepo;
using ServiceCatalogue.Shared.Response;
using Microsoft.Extensions.Logging;

namespace ServiceCatalogue.Business.Services.ServerOsServices
{
    public class TblServerOService : ITblServerOService
    {
        private readonly ITblServerORepository _repository;
        private readonly ILogger<TblServerOService> _logger;

        public TblServerOService(ITblServerORepository repository, ILogger<TblServerOService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task AddAsync(TblServerOCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ServerOsname))
                throw new ArgumentException("ServerOsname cannot be empty or whitespace.");
            var serverOsExists = await _repository.GetByNameAsync(dto.ServerOsname) != null;
            if (serverOsExists)
                throw new ArgumentException($"Server OS with Name {dto.ServerOsname} already exists.");
            var entity = new TblServerO
            {
                ServerOSName = dto.ServerOsname,
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.UtcNow
            };
            await _repository.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(TblServerOUpdateDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                _logger.LogWarning("Update failed: TblServerO with ID {Id} not found.", dto.Id);
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.ServerOsname))
            {
                throw new ArgumentException("ServerOsname cannot be empty or whitespace.");
            }
            if (!dto.ServerOsname.Equals(entity.ServerOSName, StringComparison.OrdinalIgnoreCase))
            {
                var serverOsExists = await _repository.GetByNameAsync(dto.ServerOsname, dto.Id) != null;
                if (serverOsExists)
                {
                    throw new ArgumentException($"Server OS with Name {dto.ServerOsname} already exists.");
                }
            }
            entity.ServerOSName = dto.ServerOsname;
            entity.IsActive = dto.IsActive;
            entity.LastUpdatedUser = dto.LastUpdatedUser;
            entity.LastUpdatedDate = DateTime.UtcNow;
            var result = await _repository.UpdateAsync(entity);
            if (!result)
            {
                _logger.LogWarning("Failed to save changes for TblServerO with ID {Id}.", dto.Id);
            }
            return result;
        }
        public async Task<Results> DeleteAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                return result;
            }
            catch (Exception ex)
            {
                return Results.Fail($"An error occurred while deleting the server OS: {ex.Message}");
            }
        }


        public async Task<TblServerODto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : new TblServerODto
            {
                Id = entity.Id,
                ServerOsname = entity.ServerOSName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate
            };
        }

        public async Task<IEnumerable<TblServerODto>> GetAllAsync() =>
            (await _repository.GetAllAsync()).Select(entity => new TblServerODto
            {
                Id = entity.Id,
                ServerOsname = entity.ServerOSName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate
            });

        public async Task<IEnumerable<TblServerODto>> GetByNameOrKeywordAsync(string keyword) =>
            (await _repository.GetByNameOrKeywordAsync(keyword)).Select(entity => new TblServerODto
            {
                Id = entity.Id,
                ServerOsname = entity.ServerOSName,
                IsActive = entity.IsActive,
                CreatedDate = entity.CreatedDate
            });

        public async Task<int> GetCountAsync() =>
            await _repository.GetCountAsync();
        public async Task<int> GetCountsAsync() =>
    await _repository.GetCountsAsync();
    }
}
