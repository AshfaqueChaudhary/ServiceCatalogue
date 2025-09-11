using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerTypeDto
{
    public class TblServerTypeUpdateDto
    {
        public int Id { get; set; }
        public string ServerTypeName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int? LastUpdatedUser { get;  set; }
    }
}
