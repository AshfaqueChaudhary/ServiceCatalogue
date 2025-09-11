using ServiceCatalogue.Business.Dtos.ConfigurationDtos;

public class EmailSettingsDetailsDto
{
    // حقول EmailSettings
    public int Id { get; set; }
    public int? Emp_No { get; set; }
    public string? Emp_Name { get; set; }
    public string? EmailName { get; set; }
    public bool Status { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }

    // تفاصيل ConfigurationSettings المرتبطة
    public List<ConfigurationSettingReadDto> LinkedConfigurationSettings { get; set; } = new List<ConfigurationSettingReadDto>();
}