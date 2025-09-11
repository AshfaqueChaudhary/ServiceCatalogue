using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.DBObjectTypeDtos
{
    public class DBObjectTypeUpdateDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ObjectTypeName { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public int? LastUpdatedUser { get; set; }
    }
}
