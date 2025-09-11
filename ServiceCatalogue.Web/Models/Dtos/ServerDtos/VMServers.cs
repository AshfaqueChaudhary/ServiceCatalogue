using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Web.Models.Dtos.ServerDtos
{
    public class VMServers
    {
        [Required]
        [Display(Name = "Server Name")]
        public string ServerName { get; set; }

        [Required]
        [Display(Name = "Server IP")]
        public string ServerIP { get; set; }

        [Required]
        [Display(Name = "OS Name")]
        public int SelectedOSId { get; set; }

        [Required]
        [Display(Name = "OS Version")]
        public int SelectedOSVersionId { get; set; }

        [Required]
        [Display(Name = "Environment")]
        public int SelectedEnvId { get; set; }

        [Required]
        [Display(Name = "Server Type")]
        public int SelectedServerTypeId { get; set; }
        [Required]
        [Display(Name = "Data Base")]
        public int SelectedDataBaseId { get; set; }
        [Required]
        [Display(Name = "Server Zone")]
        public int SelectedServerZoneId { get; set; }

        [Required]
        [Display(Name = "Server Owner")]
        public int SelectedOwnerId { get; set; }

        [Display(Name = "Status")]
        public bool IsActive { get; set; }

        public string Description { get; set; }

        // Dropdowns
        public IEnumerable<SelectListItem> OSOptions { get; set; }
        public IEnumerable<SelectListItem> OSVersionOptions { get; set; }
        public IEnumerable<SelectListItem> EnvOptions { get; set; }
        public IEnumerable<SelectListItem> ServerTypeOptions { get; set; }
        public IEnumerable<SelectListItem> OwnerOptions { get; set; }
        public IEnumerable<SelectListItem> DataBaseOptions { get; set; }
        public IEnumerable<SelectListItem> ServerZoneOptions { get; set; }
    }
}
