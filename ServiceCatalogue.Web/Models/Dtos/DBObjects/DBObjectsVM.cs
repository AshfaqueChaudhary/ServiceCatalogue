using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Models.Dtos.DBObjects
{
    public class DBObjectsVM
    {
        public IEnumerable<SelectListItem> DatabaseOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> ApplicationOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> ObjectTypeOptions { get; set; } = new List<SelectListItem>();
    }

    //public class DatabaseSelectDto
    //{
    //    public int Id { get; set; }
    //    public string DbName { get; set; } = "";
    //    public string? ServerName { get; set; }
    //}

    //public class ApplicationSelectDto
    //{
    //    public int Id { get; set; }
    //    public string AppName { get; set; } = "";
    //}
}
