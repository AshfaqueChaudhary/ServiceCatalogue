using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.DataAccess.Models
{
    [Table("UserTypes")]
    public class UserType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TypeName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(256)]
        public string? CreatedBy { get; set; }

        public DateTime? LastUpdatedDate { get; set; }

        [MaxLength(256)]
        public string? LastUpdatedBy { get; set; }

        // Navigation Properties
        [InverseProperty("UserType")]
        public virtual ICollection<User> Users { get; set; } = new List<User>();

        [InverseProperty("UserType")]
        public virtual ICollection<UserPagePermission> UserPagePermissions { get; set; } = new List<UserPagePermission>();
    }
}