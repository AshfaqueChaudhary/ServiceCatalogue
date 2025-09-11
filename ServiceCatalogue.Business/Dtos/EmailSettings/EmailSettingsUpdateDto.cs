using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.EmailDtos
{
    public class EmailSettingsUpdateDto
    {
        public int Id { get; set; } // إضافة حقل المعرف
        [Required]
        public int Emp_No { get; set; }
        [StringLength(256)]
        public string? Emp_Name { get; set; }
        [Required]
        [StringLength(256)]
        public string EmailName { get; set; }
        public bool Status { get; set; }

        // تعديل: قائمة من ConfigurationSettingIds بدل حقل واحد
        public List<int>? ConfigurationSettingIds { get; set; } = new List<int>();
    }
}