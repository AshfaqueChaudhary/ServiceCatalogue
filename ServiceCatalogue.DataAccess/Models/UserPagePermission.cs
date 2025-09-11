using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.DataAccess.Models
{
    [Table("UserPagePermissions")]
    public class UserPagePermission
    {
        [Key]
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int? UserTypeId { get; set; }

        public int PageId { get; set; }

        public bool CanView { get; set; } = true;
        public bool CanCreate { get; set; } = false;
        public bool CanEdit { get; set; } = false;
        public bool CanDelete { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(256)]
        public string? CreatedBy { get; set; }

        public DateTime? LastUpdatedDate { get; set; }

        [MaxLength(256)]
        public string? LastUpdatedBy { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("UserTypeId")]
        public virtual UserType? UserType { get; set; }

        [ForeignKey("PageId")]
        public virtual Page Page { get; set; } = null!;
    }
}