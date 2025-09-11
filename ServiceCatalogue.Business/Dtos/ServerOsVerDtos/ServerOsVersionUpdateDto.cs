using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOsVerDtos
{
    /// <summary>
    /// DTO لتحديث سجل موجود لـ Server OS Version.
    /// </summary>
    public class ServerOsVersionUpdateDto
    {
        public int Id { get; set; }
        public string ServerOsverName { get; set; } = null!;
        public bool IsActive { get; set; }
     //   public int LastUpdatedUser { get; set; }
    }
}
