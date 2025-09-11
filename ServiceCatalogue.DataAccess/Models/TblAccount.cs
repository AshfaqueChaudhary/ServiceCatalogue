// ServiceCatalogue.Api/Models/TtblAccount.cs
using ServiceCatalogue.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.Api.Models
{
    [Index("ServerId", Name = "IX_tblAccounts_ServerId")]
    public partial class TtblAccount
    {
        [Key]
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(100)]
        public string Password { get; set; } = null!; // Note: Should be hashed

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public int ServerId { get; set; }

        public int? ApplicationId { get; set; }

        [ForeignKey("ApplicationId")]
        [InverseProperty("tblAccount")]
        public virtual TblApplication? Application { get; set; }
        [ForeignKey("ServerId")]
        [InverseProperty("tblAccounts")]
        public virtual TblServer Server { get; set; } = null!;
        // --- Auditing Fields ---
        public DateTime CreatedAt { get; set; }
        [StringLength(256)]
        public string CreatedBy { get; set; } = null!;
        public DateTime? UpdatedAt { get; set; }
        [StringLength(256)]
        public string? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; } // Not used in current logic
        [StringLength(256)]
        public string? DeletedBy { get; set; } // Not used in current logic
        public virtual ICollection<ConfigurationSettings> ConfigurationSettings { get; set; } = new List<ConfigurationSettings>();// العلاقة One-to-Many مع ConfigurationSettings

    }
}