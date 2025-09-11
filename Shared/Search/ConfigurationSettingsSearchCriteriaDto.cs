namespace ServiceCatalogue.Shared.Search
{
    public class ConfigurationSettingsSearchCriteriaDto
    {
        public string? ConfigurationSettingName { get; set; } // Configuration Name
        public int? AccountId { get; set; } // Account ID
        public int? ApplicationId { get; set; } // Application ID
        public string? SenderEmail { get; set; } // Sender Email
        public string? SMTP_Server { get; set; } // SMTP Server
        public int? SMTP_Port { get; set; } // SMTP Port
        public string? ToEmailId { get; set; } // To Email ID
        public string? CCEmailId { get; set; } // CC Email ID
        public string? TargetStartTime { get; set; } // Target Start Time
        public bool? IsActive { get; set; } // Status
        public string? LinkedEmails { get; set; } // Linked Emails (search by email setting names)
    }
}
