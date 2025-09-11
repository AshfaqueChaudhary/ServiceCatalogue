using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerDtos
{
   public class VServerViewDto
    {
        public int? database;

        public int Id { get; set; }
        public string ServerName { get; set; } = null!;
        public string ServerIP { get; set; } = null!;
        public string ServerOSName { get; set; } = null!;
        public int ServerOSId{ get; set; }
        public string ServerOSVerName { get; set; } = null!;
        public int ServerOSVerId { get; set; }
        public string ServerEnvName { get; set; } = null!;
        public int ServerEnvId { get; set; }
        public string ServerTypeName { get; set; } = null!;
        public int ServerTypeId { get; set; } 
        public string ServerOwnerName { get; set; } = null!;
        public int ServerOwnerId { get; set; }
        public int? ServerZoneId { get; set; }
        public string ServerZoneName { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get;  set; }
        public int CreatedBy { get;  set; }
        public DateTime? LastUpdatedDate { get;  set; }
        public int? LastUpdatedBy { get; set; }
        public int? Zone { get; set; }
        public int? DomainId { get; set; }
    }
}
