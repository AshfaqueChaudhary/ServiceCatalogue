using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerOsDtos
{
   public class TblServerOUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ServerOsname { get; set; }

        public bool IsActive { get; set; }

        [StringLength(50)]
        public string? LastUpdatedUser { get; set; }
    }
}
