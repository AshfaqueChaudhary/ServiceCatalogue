using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Business.Dtos.ServerOsDtos;
using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.Business.Dtos.ServerTypeDto;
using ServiceCatalogue.Business.Dtos.ServerZoneDtos;
using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;

namespace ServiceCatalogue.Web.Services
{
    public class ServersService
    {
        private readonly ApiService _apiService;

        public ServersService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IEnumerable<VServerViewDto>> GetAllServersAsync()
        {
            //return await _apiService.GetAsync<IEnumerable<VServerViewDto>>("api/VServer/GetAll");
            return await _apiService.GetAsync<IEnumerable<VServerViewDto>>("api/VServer");
        }

        public async Task<int> GetServersCountAsync()
        {
            //return await _apiService.GetAsync<IEnumerable<VServerViewDto>>("api/VServer/GetAll");
            return await _apiService.GetAsync<int>("api/VServer/count");
        }

        public async Task<VServerViewDto> GetServerByIdAsync(int id)
        {
            //return await _apiService.GetByIdAsync<VServerViewDto>($"api/VServer/{id}");
            return await _apiService.GetByIdAsync<VServerViewDto>($"api/VServer/by-id/{id}");
        }

        public async Task<VServerViewDto> GetServerByNameAsync(string name)
        {
            //return await _apiService.GetByIdAsync<VServerViewDto>($"api/VServer/{id}");
            return await _apiService.GetByIdAsync<VServerViewDto>($"api/VServer/{name}");
        }

        public async Task<VServerViewDto> InsertServerAsync(VServerCreateDto server)
        {
            return await _apiService.InsertAsync<VServerCreateDto, VServerViewDto>("api/VServer", server);
        }

        public async Task UpdateServerAsync(VServerUpdateDto server)
        {
            await _apiService.UpdateAsync("api/VServer", server);
        }

        public async Task<HttpResponseMessage> DeleteServerAsync(int id)
        {
            // إرجاع الـ HttpResponseMessage مباشرة
            return await _apiService.DeleteaAsync($"api/VServer/{id}");
        }

        //lookup options from ServiceCatalogue.Api
        public async Task<IEnumerable<TblServerODto>> GetOSOptionsAsync()
        {
            //return await _apiService.GetAsync<IEnumerable<LookupDto>>("api/TblServerO");
            return await _apiService.GetAsync<IEnumerable<TblServerODto>>("api/TblServerO");
        }

        public async Task<IEnumerable<ServerOsVersionReadDto>> GetOSVersionOptionsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ServerOsVersionReadDto>>("api/ServerOSVersion");
        }

        public async Task<IEnumerable<TblServerEnvReadDto>> GetEnvOptionsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblServerEnvReadDto>>("api/TblServerEnv");
        }

        public async Task<IEnumerable<TblServerTypeReadDto>> GetServerTypeOptionsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<TblServerTypeReadDto>>("api/TblServerType");
        }

        public async Task<IEnumerable<ServerOwnerReadDto>> GetOwnerOptionsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ServerOwnerReadDto>>("api/ServerOwner");
        }

        public async Task<IEnumerable<ReadServerZoneDto>> GetZoneOptionsAsync()
        {
            return await _apiService.GetAsync<IEnumerable<ReadServerZoneDto>>("api/ServerZone");
        }

        public async Task<IEnumerable<VServerViewDto>> SearchServersAsync(
        string serverName = null,
        int? serverOSId = null,
        int? serverOSVerId = null,
        int? serverEnvId = null,
        int? serverTypeId = null,
        int? serverOwnerId = null,
        int? serverZoneId = null,
        string serverIP = null,
        bool? isActive = null,
        string description = null,
        string osName = null,
        string ownerName = null,
        string envName = null,
        string typeName = null)
        {
            try
            {
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(serverName))
                    queryParams.Add($"serverName={Uri.EscapeDataString(serverName)}");
                if (!string.IsNullOrEmpty(serverIP))
                    queryParams.Add($"serverIP={Uri.EscapeDataString(serverIP)}");
                if (serverOSId.HasValue)
                    queryParams.Add($"serverOSId={serverOSId}");
                if (serverOSVerId.HasValue)
                    queryParams.Add($"serverOSVerId={serverOSVerId}");
                if (serverEnvId.HasValue)
                    queryParams.Add($"serverEnvId={serverEnvId}");
                if (serverTypeId.HasValue)
                    queryParams.Add($"serverTypeId={serverTypeId}");
                if (serverOwnerId.HasValue)
                    queryParams.Add($"serverOwnerId={serverOwnerId}");
                if (serverZoneId.HasValue)
                    queryParams.Add($"serverZoneId={serverZoneId}");
                if (isActive.HasValue)
                    queryParams.Add($"isActive={isActive}");
                if (!string.IsNullOrEmpty(description))
                    queryParams.Add($"description={Uri.EscapeDataString(description)}");
                if (!string.IsNullOrEmpty(osName))
                    queryParams.Add($"osName={Uri.EscapeDataString(osName)}");
                if (!string.IsNullOrEmpty(ownerName))
                    queryParams.Add($"ownerName={Uri.EscapeDataString(ownerName)}");
                if (!string.IsNullOrEmpty(envName))
                    queryParams.Add($"envName={Uri.EscapeDataString(envName)}");
                if (!string.IsNullOrEmpty(typeName))
                    queryParams.Add($"typeName={Uri.EscapeDataString(typeName)}");

                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var endpoint = $"api/VServer/search{queryString}";

                Console.WriteLine($"ServersService - Calling search endpoint: {endpoint}");

                try
                {
                    return await _apiService.GetSearchWithStructuredResponseAsync<VServerViewDto>(endpoint);
                }
                catch (Exception)
                {
                    return await _apiService.GetAsync<IEnumerable<VServerViewDto>>(endpoint);
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("User is not authorized to perform Server search");
                throw; // Re-throw to be handled by the calling code
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server SearchServerAsync - Unexpected Error: {ex.Message}");
                // For search operations, return empty list instead of throwing
                return new List<VServerViewDto>();
            }
        }
    }
}
