using ServiceCatalogue.Api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.DataAccess.Models
{
    public class ConfigurationSettings
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string ConfigurationSettingName { get; set; }
        [Required]
        public int ApplicationId { get; set; } // FK to TblApplication
        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string SenderEmail { get; set; }
        [Required]
        [StringLength(256)]
        public string SMTP_Server { get; set; }
        [Required]
        [Range(1, 65535)]
        public int SMTP_Port { get; set; }
        [StringLength(1000)]
        public string? ToEmailId { get; set; }
        [StringLength(1000)]
        public string? CCEmailId { get; set; }
        [Required]
        public int AccountId { get; set; } // FK to TblAccount
        [Required]
        public TimeSpan TargetStartTime { get; set; }
        public bool IsActive { get; set; } = true;
        // Audit Fields
        public DateTime CreatedAt { get; set; }
        [StringLength(256)]
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        [StringLength(256)]
        public string? UpdatedBy { get; set; }
        // Navigation Properties
        [ForeignKey("ApplicationId")]
        public virtual TblApplication Application { get; set; } = null!;
        [ForeignKey("AccountId")]
        public virtual TtblAccount Account { get; set; } = null!;
        // Many-to-Many relationship via EmailConfiguration
        public virtual ICollection<EmailConfiguration> EmailConfigurations { get; set; } = new List<EmailConfiguration>();
    }
}