using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.DataBaseDtos
{
    public class TblDatabaseUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string DbName { get; set; }
        public int DbTypeId { get; set; }

        [StringLength(100)]
        public string DbDesc { get; set; }

        public int ServerId { get; set; }

        public bool IsActive { get; set; }

        public bool DbNeedToMoveToRac { get; set; }

        public bool DbMovedToRac { get; set; }

        public int? LastUpdatedBy { get; set; }
    }
}
