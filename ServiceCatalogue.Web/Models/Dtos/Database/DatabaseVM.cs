using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Web.Models.Dtos.Database
{
    public class DatabaseVM
    {
        [Required]
        [Display(Name = "Database Name")]
        public string DbName { get; set; }

        [Display(Name = "Description")]
        public string DbDesc { get; set; }

        [Required]
        [Display(Name = "Server")]
        public int SelectedServerId { get; set; }

        [Display(Name = "Database Type")]
        public int SelectedDbTypeId { get; set; }

        [Display(Name = "Status")]
        public bool IsActive { get; set; }

        [Display(Name = "Need to Move to RAC")]
        public bool DbNeedToMoveToRac { get; set; }

        [Display(Name = "Moved to RAC")]
        public bool DbMovedToRac { get; set; }

        // Dropdowns
        public IEnumerable<SelectListItem> ServerOptions { get; set; }
        public IEnumerable<SelectListItem> DbTypeOptions { get; set; }
    }
}
