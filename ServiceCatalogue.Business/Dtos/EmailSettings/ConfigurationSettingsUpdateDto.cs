using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.ConfigurationDtos
{
    public class ConfigurationSettingsUpdateDto
    {
        [Required(ErrorMessage = "ID is required.")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Configuration name is required.")]
        [StringLength(100, ErrorMessage = "Configuration name cannot exceed 100 characters.")]
        public string ConfigurationSettingName { get; set; }

        [Required(ErrorMessage = "Application selection is required.")]
        public int ApplicationId { get; set; }

        [Required(ErrorMessage = "Account selection is required.")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Sender email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(256)]
        public string SenderEmail { get; set; }

        [Required(ErrorMessage = "SMTP server is required.")]
        [StringLength(256)]
        public string SMTP_Server { get; set; }

        [Required(ErrorMessage = "SMTP port is required.")]
        [Range(1, 65535, ErrorMessage = "SMTP port must be between 1 and 65535.")]
        public int SMTP_Port { get; set; }

        [StringLength(1000)]
        public string? ToEmailId { get; set; }

        [StringLength(1000)]
        public string? CCEmailId { get; set; }

        [Required(ErrorMessage = "Target start time is required.")]
        public TimeSpan TargetStartTime { get; set; }

        public bool IsActive { get; set; }

        // قائمة IDs الجديدة لـ EmailSettings (ستحل محل القديمة)
        public List<int> EmailSettingIds { get; set; } = new List<int>();
    }
}