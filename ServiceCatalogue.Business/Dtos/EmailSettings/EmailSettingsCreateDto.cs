using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.EmailDtos
{
    public class EmailSettingsCreateDto
    {
        [Required]
        public int Emp_No { get; set; }
        [StringLength(256)]
        public string? Emp_Name { get; set; }
        [Required]
        [StringLength(256)]
        public string EmailName { get; set; }
        public bool Status { get; set; } = true;
        public List<int>? ConfigurationSettingIds { get; set; } = new List<int>();


    }
}