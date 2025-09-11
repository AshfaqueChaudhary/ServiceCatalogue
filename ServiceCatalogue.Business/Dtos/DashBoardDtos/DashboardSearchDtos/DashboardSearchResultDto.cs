using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.AccountDtos;
using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using ServiceCatalogue.Business.Dtos.ApplicationTypeDtos;
using ServiceCatalogue.Business.Dtos.DataBaseDtos;
using ServiceCatalogue.Business.Dtos.DomainDtos;
using ServiceCatalogue.Business.Dtos.ServerDtos;
using ServiceCatalogue.Business.Dtos.ServerOsVerDtos;
using ServiceCatalogue.Business.Dtos.ServerOwnerDtos;
using ServiceCatalogue.Business.Dtos.ServerTypeDto;
using ServiceCatalogue.Business.Dtos.ServerZoneDtos;
using ServiceCatalogue.Business.Dtos.TblServerEnvDtos;

namespace ServiceCatalogue.Business.Dtos.DashBoardDtos
{
    public class DashboardSearchResultDto
    {
        public List<VServerViewDto> Servers { get; set; } = new List<VServerViewDto>();
        public List<AccountReadDto> Accounts { get; set; } = new List<AccountReadDto>();
        public List<ApplicationReadDto> Applications { get; set; } = new List<ApplicationReadDto>();
        public List<DomainReadDto> Domains { get; set; } = new List<DomainReadDto>();
        public List<ServerOwnerReadDto> ServerOwners { get; set; } = new List<ServerOwnerReadDto>();
        public List<ApplicationTypeReadDto> ApplicationTypes { get; set; } = new List<ApplicationTypeReadDto>();
        public List<ServerOsVersionReadDto> ServerOsVersions { get; set; } = new List<ServerOsVersionReadDto>();
        public List<ReadServerZoneDto> ServerZones { get; set; } = new List<ReadServerZoneDto>();
        public List<TblDatabaseReadDto> Databases { get; set; } = new List<TblDatabaseReadDto>();
        public List<TblServerEnvReadDto> ServerEnvs { get; set; } = new List<TblServerEnvReadDto>();
        public List<TblServerTypeReadDto> ServerTypes { get; set; } = new List<TblServerTypeReadDto>();
    }
}