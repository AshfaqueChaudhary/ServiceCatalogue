using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.DataAccess.Models
{
    [Table("Pages")]
    public class Page
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string PageName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Controller { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? IconClass { get; set; }

        public int? ParentPageId { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsMainMenu { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(256)]
        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? LastUpdatedDate { get; set; }

        [MaxLength(256)]
        public string? LastUpdatedBy { get; set; }

        // Navigation Properties
        [ForeignKey("ParentPageId")]
        public virtual Page? ParentPage { get; set; }

        [InverseProperty("ParentPage")]
        public virtual ICollection<Page> ChildPages { get; set; } = new List<Page>();

        [InverseProperty("Page")]
        public virtual ICollection<UserPagePermission> UserPagePermissions { get; set; } = new List<UserPagePermission>();
    }
}