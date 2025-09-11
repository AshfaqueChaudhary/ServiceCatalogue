using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.DataBaseDtos
{
    public class TblDatabaseCreateDto
    {
        [Required]
        [StringLength(50)]
        public string DbName { get; set; }

        [StringLength(100)]
        public string DbDesc { get; set; }

        [Required]
        public int ServerId { get; set; }

        public int DbTypeId { get; set; }

        public bool IsActive { get; set; } = true;

        public bool DbNeedToMoveToRac { get; set; }

        public bool DbMovedToRac { get; set; }

        public int CreatedBy { get; set; }
    }
}
