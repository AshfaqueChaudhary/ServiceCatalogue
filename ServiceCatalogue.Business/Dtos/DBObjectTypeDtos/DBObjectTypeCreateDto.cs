using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.DBObjectTypeDtos
{
    public class DBObjectTypeCreateDto
    {
        [Required]
        [StringLength(100)]
        public string ObjectTypeName { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public int CreatedBy { get; set; }
    }
}
