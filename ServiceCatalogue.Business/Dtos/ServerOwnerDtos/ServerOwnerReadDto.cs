using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOwnerDtos
{
    /// <summary>
    /// DTO لقراءة بيانات سجل Server Owner.
    /// </summary>
    public class ServerOwnerReadDto
    {
        public int Id { get; set; }
        public string ServerOwnerName { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string? LastUpdatedUser { get; set; }
    }
}
