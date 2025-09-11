using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Web.Models.Dtos.Domain
{
    public class DomainVM
    {
        [Required]
        [Display(Name = "Domain Name")]
        [StringLength(100, ErrorMessage = "Domain name cannot exceed 100 characters")]
        public string DomainName { get; set; }

        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Server")]
        public int SelectedServerId { get; set; }

        [Display(Name = "Application")]
        public int? SelectedApplicationId { get; set; }

        [Display(Name = "Status")]
        public bool IsActive { get; set; } = true;

        // Dropdown options
        public IEnumerable<SelectListItem> ServerOptions { get; set; }
        public IEnumerable<SelectListItem> ApplicationOptions { get; set; }
    }
}
