using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOwnerDtos
{
    /// <summary>
    /// DTO لتحديث سجل موجود لـ Server Owner.
    /// </summary>
    public class ServerOwnerUpdateDto
    {
        public int Id { get; set; }
        public string ServerOwnerName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int LastUpdatedUser { get; set; }
    }
}
