using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Models.Dtos.Configuration
{
    public class ConfigurationVM
    {
        public IEnumerable<SelectListItem> AppOptions { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> AccountOptions { get; set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> EmailOptions { get; set; } = new List<SelectListItem>();
    }
}
