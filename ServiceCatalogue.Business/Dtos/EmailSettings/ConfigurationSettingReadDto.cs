public class ConfigurationSettingReadDto
{
    public int Id { get; set; }
    public string? ConfigurationSettingName { get; set; }
  //  public string? ConfigurationValue { get; set; }
    // أضف حقول ConfigurationSetting الأخرى التي تريد إرجاعها
    public bool? IsActive { get; set; }
}