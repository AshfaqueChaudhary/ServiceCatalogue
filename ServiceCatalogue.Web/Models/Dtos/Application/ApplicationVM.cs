using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Web.Models.Dtos.Application
{
    public class ApplicationVM
    {
        [Required]
        [Display(Name = "Application Name")]
        public string ApplicationName { get; set; }

        [Required]
        [Display(Name = "Application Type")]
        public int SelectedApplicationTypeId { get; set; }

        [Required]
        [Display(Name = "Server")]
        public int SelectedServerId { get; set; }

        [Display(Name = "Installed Path")]
        public string InstalledPath { get; set; }

        [Display(Name = "URL")]
        public string Url { get; set; }

        [Display(Name = "Status")]
        public bool IsActive { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        // Dropdowns
        public IEnumerable<SelectListItem> ApplicationTypeOptions { get; set; }
        public IEnumerable<SelectListItem> ServerOptions { get; set; }
    }
}
