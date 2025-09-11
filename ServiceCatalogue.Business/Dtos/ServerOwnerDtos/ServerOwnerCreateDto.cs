using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOwnerDtos
{
    /// <summary>
    /// DTO لإنشاء سجل جديد لـ Server Owner.
    /// </summary>
    public class ServerOwnerCreateDto
    {
        // اسم مالك السيرفر
        public string ServerOwnerName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
