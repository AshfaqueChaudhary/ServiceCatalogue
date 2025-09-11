using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.UserTypeDtos
{
    public class UserTypeUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Type name is required")]
        [StringLength(100, ErrorMessage = "Type name cannot exceed 100 characters")]
        public string TypeName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
        
        public string? LastUpdatedBy { get; set; }
    }
}
