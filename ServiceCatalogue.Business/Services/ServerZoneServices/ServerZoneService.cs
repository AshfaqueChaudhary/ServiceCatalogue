using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.ServerZoneDtos;
using ServiceCatalogue.DataAccess.Repository.ServerZoneRepo;
using ServiceCatalogue.Shared.Response;

namespace ServiceCatalogue.Business.Services.ServerZoneServices
{
    public class ServerZoneService : IServerZoneService
    {
        private readonly IServerZoneRepository _repository;

        public ServerZoneService(IServerZoneRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ReadServerZoneDto>> GetAllAsync()
        {
            var serverZones = await _repository.GetAllAsync();
            return serverZones.Select(s => new ReadServerZoneDto
            {
                Id = s.Id,
                ZoneName = s.ZoneName,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate
            });
        }

        public async Task<ReadServerZoneDto?> GetByIdAsync(int id)
        {
            var serverZone = await _repository.GetByIdAsync(id);
            if (serverZone == null) return null;

            return new ReadServerZoneDto
            {
                Id = serverZone.Id,
                ZoneName = serverZone.ZoneName,
                IsActive = serverZone.IsActive,
                CreatedDate = serverZone.CreatedDate
            };
        }

        public async Task<IEnumerable<ReadServerZoneDto>> GetByNameOrKeywordAsync(string keyword)
        {
            var serverZones = await _repository.GetByNameOrKeywordAsync(keyword);
            return serverZones.Select(s => new ReadServerZoneDto
            {
                Id = s.Id,
                ZoneName = s.ZoneName,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate
            });
        }

        public async Task<int> GetCountAsync()
        {
            return await _repository.GetCountAsync();
        }
        public async Task<int> GetCountsAsync()
        {
            return await _repository.GetCountsAsync();
        }

        public async Task<ReadServerZoneDto> CreateAsync(CreateServerZoneDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ZoneName)) throw new ArgumentException("Zone name is required");
            var serverZoneExists = await _repository.GetByNameAsync(dto.ZoneName) != null;
            if (serverZoneExists) throw new ArgumentException($"Server Zone with Name {dto.ZoneName} already exists");
            var serverZone = new TblServerZone
            {
                ZoneName = dto.ZoneName,
                IsActive = dto.IsActive,
                CreatedDate = DateTime.UtcNow,
            };

            var created = await _repository.CreateAsync(serverZone);
            return new ReadServerZoneDto
            {
                Id = created.Id,
                ZoneName = created.ZoneName,
                IsActive = created.IsActive,
                CreatedDate = created.CreatedDate
            };
        }

        public async Task<ReadServerZoneDto?> UpdateAsync(UpdateServerZoneDto dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) return null;

            if (string.IsNullOrWhiteSpace(dto.ZoneName))
                throw new ArgumentException("Zone name is required");

            // Check if ZoneName has changed
            if (existing.ZoneName != dto.ZoneName)
            {
                // If changed, check for duplicate name
                var serverZoneExists = await _repository.GetByNameAsync(dto.ZoneName);
                if (serverZoneExists != null && serverZoneExists.Id != dto.Id)
                    throw new ArgumentException($"Server Zone with Name {dto.ZoneName} already exists");
            }

            // Update fields
            existing.ZoneName = dto.ZoneName;
            existing.LastUpdatedDate = DateTime.UtcNow;
            existing.IsActive = dto.IsActive;

            var updated = await _repository.UpdateAsync(existing);
            return new ReadServerZoneDto
            {
                Id = updated!.Id,
                ZoneName = updated.ZoneName,
                IsActive = updated.IsActive,
                CreatedDate = updated.CreatedDate,
            };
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
                return Results.Fail($"An error occurred while deleting the server zone: {ex.Message}");
            }
        }
    }


}
