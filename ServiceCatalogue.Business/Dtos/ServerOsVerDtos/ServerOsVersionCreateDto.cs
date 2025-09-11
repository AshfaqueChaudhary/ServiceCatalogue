using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOsVerDtos
{
   public class ServerOsVersionCreateDto
    {
        public string ServerOsverName { get; set; } = null!;
        public bool IsActive { get; set; }
       // public string CreatedBy { get; set; }
    }
}
