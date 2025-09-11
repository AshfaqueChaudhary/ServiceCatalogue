using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerTypeDto
{
    public class TblServerTypeCreateDto
    {
        public string ServerTypeName { get; set; } = null!;
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
    }
}
