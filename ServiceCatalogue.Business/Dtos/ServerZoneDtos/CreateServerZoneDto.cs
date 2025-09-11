using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerZoneDtos
{
   public class CreateServerZoneDto
    {
        public string ZoneName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
