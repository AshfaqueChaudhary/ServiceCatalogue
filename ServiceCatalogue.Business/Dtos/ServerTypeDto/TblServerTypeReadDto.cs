using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerTypeDto
{
    public class TblServerTypeReadDto
    {
        public int Id { get; set; }
        public string ServerTypeName { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? LastUpdatedDate { get;  set; }
        public int? LastUpdatedUser { get;  set; }
    }
}
