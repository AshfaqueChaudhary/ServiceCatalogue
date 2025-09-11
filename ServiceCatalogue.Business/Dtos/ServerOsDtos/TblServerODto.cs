using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOsDtos
{
    public class TblServerODto
    {
        public int Id { get; set; }
        public string ServerOsname { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
