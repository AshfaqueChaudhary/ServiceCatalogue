using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Models.Dtos.EmailSetting
{
    public class EmailSettingVM
    {
        // Properties for the view
        public int? SelectedEmailId { get; set; }

        // Optional collections for dropdowns if needed
        public IEnumerable<SelectListItem> ConfigurationOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> StatusOptions { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Active" },
            new SelectListItem { Value = "0", Text = "Inactive" }
        };

        // For displaying in tables
        public string DateFormatString { get; set; } = "MM/dd/yyyy";

        // For search functionality
        public string SearchTerm { get; set; }

        // For any specific configuration
        //public Dictionary<string, string> ConfigurationOptions { get; set; } = new Dictionary<string, string>();
    }
}
