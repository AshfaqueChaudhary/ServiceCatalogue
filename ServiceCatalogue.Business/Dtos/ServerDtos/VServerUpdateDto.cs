using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerDtos
{
   public class VServerUpdateDto
    {
        public int Id { get; set; }  // المعرف الأساسي
        public string ServerName { get; set; } = null!;
        public string ServerIP { get; set; } = null!;
        public int ServerOSId { get; set; }
        public int ServerOSVerId { get; set; }
        public int ServerEnvId { get; set; }
        public int ServerTypeId { get; set; }
        public int ServerZoneId { get; set; }
        public int ServerOwnerId { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
