using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCatalogue.DataAccess.Models
{
    public class EmailConfiguration
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(EmailSettings))]
        public int EmailId { get; set; }

        [ForeignKey(nameof(ConfigurationSettings))]
        public int ConfigurationId { get; set; }

        public DateTime CreatedAt { get; set; }

        public string ConfigName { get; set; } = string.Empty;

        [StringLength(256)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [StringLength(256)]
        public string? UpdatedBy { get; set; }

        // Navigation Properties
        public virtual EmailSettings EmailSettings { get; set; } = null!;
        public virtual ConfigurationSettings ConfigurationSettings { get; set; } = null!;
    }
}