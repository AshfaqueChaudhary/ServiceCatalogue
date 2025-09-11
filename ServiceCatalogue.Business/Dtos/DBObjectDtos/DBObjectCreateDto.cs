using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.DBObjectDtos
{
    public class DBObjectCreateDto
    {
        [Required]
        [StringLength(200)]
        public string ObjectName { get; set; } = null!;

        [Required]
        public int ObjectTypeId { get; set; }

        [StringLength(100)]
        public string? Schema { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public int DatabaseId { get; set; }

        public int? ApplicationId { get; set; }

        public int CreatedBy { get; set; }
    }
}
