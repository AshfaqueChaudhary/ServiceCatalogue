using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.DataAccess.Models
{
    [Table("Users")]
    public partial class User
    {
        [Key]
        public int UserID { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? UserName { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Password { get; set; }

        [StringLength(250)]
        [Unicode(false)]
        public string? EmployeeName { get; set; }

        public int? TypeID { get; set; }

        public bool? Valid { get; set; } = true;

        // Enhanced user management properties
        public bool UseActiveDirectoryAuth { get; set; } = true;
        public int TokenExpiryMinutes { get; set; } = 60;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(256)]
        public string? CreatedBy { get; set; }

        public DateTime? LastUpdatedDate { get; set; }

        [MaxLength(256)]
        public string? LastUpdatedBy { get; set; }

        // Navigation Properties
        [ForeignKey("TypeID")]
        public virtual UserType? UserType { get; set; }

        [InverseProperty("User")]
        public virtual ICollection<UserPagePermission> UserPagePermissions { get; set; } = new List<UserPagePermission>();
    }
}