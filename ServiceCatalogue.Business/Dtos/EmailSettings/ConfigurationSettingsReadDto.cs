namespace ServiceCatalogue.Business.Dtos.ConfigurationDtos
{
    public class ConfigurationSettingsReadDto
    {
        public int Id { get; set; }
        public string ConfigurationSettingName { get; set; }
        public int ApplicationId { get; set; }
        public string? ApplicationName { get; set; } // سيتم تعبئته يدوياً
        public int AccountId { get; set; }
        public string? AccountName { get; set; } // سيتم تعبئته يدوياً
        public string SenderEmail { get; set; }
        public string SMTP_Server { get; set; }
        public int SMTP_Port { get; set; }
        public string? ToEmailId { get; set; }
        public string? CCEmailId { get; set; }
        public TimeSpan TargetStartTime { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public List<int> AssociatedEmailSettingIds { get; set; } = new List<int>();

        // الجديد المطلوب
        public List<int> LinkedConfigurationSettingIds { get; set; } = new();
        public List<string> LinkedConfigurationSettingNames { get; set; } = new();
        public List<EmailSettingReadDtoForConfig> AssociatedEmailSettings { get; set; } = new();
    }

    public class EmailSettingReadDtoForConfig
    {
        public int Id { get; set; }
        public string? EmailName { get; set; }
        public string? Emp_Name { get; set; }
        public int Emp_No { get; set; }
        public bool Status { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
