public class EmailConfigurationReadDto
{
    public int Id { get; set; }
    public string? ConfigurationName { get; set; } // افترضنا إن فيه حقل اسمه ConfigurationName
    public int ApplicationId { get; set; }
    public string ApplicationName { get; set; }
    public string SenderEmail { get; set; }
    public string SMTP_Server { get; set; }
    public int SMTP_Port { get; set; }
    public string ToEmail { get; set; }
    public string CCEmail { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; }
    public bool IsActive { get; set; }
    public TimeSpan TargetStartTime { get;  set; }
}

public class EmailSettingsReadDto
{
    public int Id { get; set; }
    public int Emp_No { get; set; }
    public string? Emp_Name { get; set; }
    public string? EmailName { get; set; }
    public bool Status { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }

    // استبدلنا AssociatedConfigurationSettingIds بقائمة تحتوي التفاصيل
    public List<EmailConfigurationReadDto> AssociatedConfigurations { get; set; } = new List<EmailConfigurationReadDto>();

    // اختياري: لو عايز تعرض Configuration معين كـ Linked
    //public int? LinkedConfigurationSettingId { get; set; }
    //public string? LinkedConfigurationSettingName { get; set; }



    // ✅ بدل الخاصيتين، استخدم قائمة
    public List<LinkedConfigurationDto> LinkedConfigurations { get; set; } = new();
}
public class LinkedConfigurationDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}