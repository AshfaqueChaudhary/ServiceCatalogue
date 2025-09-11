using Microsoft.AspNetCore.Mvc.Rendering;

namespace ServiceCatalogue.Web.Models.Dtos.ApiEndpoint
{
    public class ApiEndpointVM
    {
        public IEnumerable<SelectListItem> ApplicationOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> HttpMethodOptions { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "GET", Text = "GET" },
            new SelectListItem { Value = "POST", Text = "POST" },
            new SelectListItem { Value = "PUT", Text = "PUT" },
            new SelectListItem { Value = "DELETE", Text = "DELETE" },
            new SelectListItem { Value = "PATCH", Text = "PATCH" },
            new SelectListItem { Value = "HEAD", Text = "HEAD" },
            new SelectListItem { Value = "OPTIONS", Text = "OPTIONS" }
        };
    }
}